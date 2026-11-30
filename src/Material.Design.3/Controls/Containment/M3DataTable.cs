using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3SortDirection
{
    None,
    Ascending,
    Descending
}

public sealed class M3DataColumn
{
    public string Key { get; init; } = string.Empty;
    public string Header { get; init; } = string.Empty;
    public double? Width { get; init; }
    public bool IsNumeric { get; init; }
    public bool IsSortable { get; init; } = true;

    public M3DataColumn() { }

    public M3DataColumn(string key, string header, double? width = null, bool isNumeric = false, bool isSortable = true)
    {
        Key = key;
        Header = header;
        Width = width;
        IsNumeric = isNumeric;
        IsSortable = isSortable;
    }
}

public sealed class M3DataRow
{
    public IReadOnlyDictionary<string, string> Cells { get; }
    public object? Tag { get; init; }

    public M3DataRow(IReadOnlyDictionary<string, string> cells, object? tag = null)
    {
        Cells = cells;
        Tag = tag;
    }

    public M3DataRow(params (string Key, string Value)[] pairs)
    {
        var dict = new Dictionary<string, string>(pairs.Length, StringComparer.Ordinal);
        foreach (var (k, v) in pairs)
            dict[k] = v;
        Cells = dict;
    }
}

/// <summary>
/// Material Design 3 Desktop Data Table supporting sortable text/numeric columns,
/// tri-state header checkbox + multi-row selection, dense/standard density, and full-bleed row hover states.
/// </summary>
public sealed class M3DataTable : Control
{
    public static readonly StyledProperty<IList<M3DataColumn>?> ColumnsProperty =
        AvaloniaProperty.Register<M3DataTable, IList<M3DataColumn>?>(nameof(Columns));

    public static readonly StyledProperty<IList<M3DataRow>?> RowsProperty =
        AvaloniaProperty.Register<M3DataTable, IList<M3DataRow>?>(nameof(Rows));

    public static readonly StyledProperty<bool> ShowCheckboxesProperty =
        AvaloniaProperty.Register<M3DataTable, bool>(nameof(ShowCheckboxes), true);

    public static readonly StyledProperty<string?> SortColumnKeyProperty =
        AvaloniaProperty.Register<M3DataTable, string?>(nameof(SortColumnKey));

    public static readonly StyledProperty<M3SortDirection> SortDirectionProperty =
        AvaloniaProperty.Register<M3DataTable, M3SortDirection>(nameof(SortDirection), M3SortDirection.None);

    public static readonly StyledProperty<bool> IsDenseProperty =
        AvaloniaProperty.Register<M3DataTable, bool>(nameof(IsDense), false);

    public IList<M3DataColumn>? Columns
    {
        get => GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    public IList<M3DataRow>? Rows
    {
        get => GetValue(RowsProperty);
        set => SetValue(RowsProperty, value);
    }

    public bool ShowCheckboxes
    {
        get => GetValue(ShowCheckboxesProperty);
        set => SetValue(ShowCheckboxesProperty, value);
    }

    public string? SortColumnKey
    {
        get => GetValue(SortColumnKeyProperty);
        set => SetValue(SortColumnKeyProperty, value);
    }

    public M3SortDirection SortDirection
    {
        get => GetValue(SortDirectionProperty);
        set => SetValue(SortDirectionProperty, value);
    }

    public bool IsDense
    {
        get => GetValue(IsDenseProperty);
        set => SetValue(IsDenseProperty, value);
    }

    public IReadOnlySet<M3DataRow> SelectedRows => _selectedRows;
    public IReadOnlyList<M3DataRow> DisplayedRows => _displayedRows;

    public event EventHandler? SelectionChanged;
    public event EventHandler? SortChanged;
    public event EventHandler<M3DataRow>? RowClicked;

    private readonly Border _frame;
    private readonly Border _headerBar;
    private readonly Grid _headerGrid;
    private readonly StackPanel _rowsHost;
    private readonly M3Checkbox _selectAllBox;
    private readonly Border _selectAllHost;
    private readonly HashSet<M3DataRow> _selectedRows = [];
    private readonly List<M3DataRow> _displayedRows = [];
    private readonly List<(M3DataRow Row, Border Root, M3Checkbox Box)> _rowVisuals = [];
    private readonly M3CollectionObserver _columnsObserver;
    private readonly M3CollectionObserver _rowsObserver;
    private bool _suppressHeaderCheck;
    private bool _suppressRowChecks;

    public M3DataTable()
    {
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Top;
        _columnsObserver = new M3CollectionObserver(RebuildAll);
        _rowsObserver = new M3CollectionObserver(() =>
        {
            PruneMissingSelection();
            RebuildAll();
        });

        _selectAllBox = new M3Checkbox
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        _selectAllBox.PropertyChanged += (_, e) =>
        {
            if (_suppressHeaderCheck || e.Property != M3Checkbox.IsCheckedProperty)
                return;
            if (_selectAllBox.IsChecked == true)
                SelectAll();
            else
                ClearSelection();
        };
        _selectAllHost = new Border
        {
            Width = 48,
            VerticalAlignment = VerticalAlignment.Stretch,
            Child = _selectAllBox
        };

        _headerGrid = new Grid();
        _headerBar = new Border
        {
            Height = 48,
            Child = _headerGrid
        };
        M3BrushBind.SetResource(_headerBar, Border.BackgroundProperty, this, "M3SurfaceContainerLow");

        var headerDivider = new M3Divider();

        _rowsHost = new StackPanel { Orientation = Orientation.Vertical, Spacing = 0 };
        var bodyScroll = new ScrollViewer
        {
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
            Content = _rowsHost
        };

        var rootGrid = new Grid
        {
            RowDefinitions = RowDefinitions.Parse("Auto,Auto,*"),
            Children = { _headerBar, headerDivider, bodyScroll }
        };
        Grid.SetRow(headerDivider, 1);
        Grid.SetRow(bodyScroll, 2);

        _frame = new Border
        {
            CornerRadius = new CornerRadius(16),
            BorderThickness = new Thickness(1),
            ClipToBounds = true,
            Child = rootGrid
        };
        M3BrushBind.SetResource(_frame, Border.BackgroundProperty, this, "M3Surface");
        M3BrushBind.SetResource(_frame, Border.BorderBrushProperty, this, "M3OutlineVariant");
        M3ScrollGuard.IsolateWheel(bodyScroll, _frame);

        VisualChildren.Add(_frame);
        LogicalChildren.Add(_frame);
    }

    public void SortBy(string columnKey)
    {
        if (string.IsNullOrWhiteSpace(columnKey) || Columns is not { } cols)
            return;

        M3DataColumn? targetCol = null;
        foreach (var c in cols)
        {
            if (string.Equals(c.Key, columnKey, StringComparison.Ordinal))
            {
                targetCol = c;
                break;
            }
        }
        if (targetCol is null || !targetCol.IsSortable)
            return;

        if (!string.Equals(SortColumnKey, columnKey, StringComparison.Ordinal))
        {
            SortColumnKey = columnKey;
            SortDirection = M3SortDirection.Ascending;
        }
        else
        {
            SortDirection = SortDirection switch
            {
                M3SortDirection.None => M3SortDirection.Ascending,
                M3SortDirection.Ascending => M3SortDirection.Descending,
                _ => M3SortDirection.None
            };
            if (SortDirection == M3SortDirection.None)
                SortColumnKey = null;
        }

        RebuildAll();
        SortChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SelectAll()
    {
        _selectedRows.Clear();
        if (Rows is { } rows)
        {
            foreach (var r in rows)
                _selectedRows.Add(r);
        }
        SyncSelectionVisuals();
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ClearSelection()
    {
        if (_selectedRows.Count == 0)
            return;
        _selectedRows.Clear();
        SyncSelectionVisuals();
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ToggleRowSelection(M3DataRow row)
    {
        if (!_selectedRows.Add(row))
            _selectedRows.Remove(row);
        SyncSelectionVisuals();
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _columnsObserver.Reattach();
        _rowsObserver.Reattach();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _columnsObserver.Detach();
        _rowsObserver.Detach();
        base.OnDetachedFromVisualTree(e);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _frame.Measure(availableSize);
        return _frame.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _frame.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ColumnsProperty ||
            change.Property == RowsProperty ||
            change.Property == ShowCheckboxesProperty ||
            change.Property == SortColumnKeyProperty ||
            change.Property == SortDirectionProperty ||
            change.Property == IsDenseProperty)
        {
            if (change.Property == ColumnsProperty)
                _columnsObserver.Attach(Columns);
            if (change.Property == RowsProperty)
            {
                _rowsObserver.Attach(Rows);
                _selectedRows.Clear();
            }
            RebuildAll();
        }
    }

    private void PruneMissingSelection()
    {
        if (_selectedRows.Count == 0)
            return;
        if (Rows is not { Count: > 0 } rows)
        {
            _selectedRows.Clear();
            return;
        }
        var current = new HashSet<M3DataRow>(rows);
        _selectedRows.RemoveWhere(r => !current.Contains(r));
    }

    private static void ClearBindingsRecursive(Visual root)
    {
        M3BrushBind.Clear(root);
        foreach (var child in root.GetLogicalDescendants().OfType<AvaloniaObject>())
            M3BrushBind.Clear(child);
    }

    private ColumnDefinitions BuildColumnDefinitions()
    {
        var defs = new ColumnDefinitions();
        if (ShowCheckboxes)
            defs.Add(new ColumnDefinition(48, GridUnitType.Pixel));

        if (Columns is { } cols)
        {
            foreach (var col in cols)
            {
                defs.Add(col.Width.HasValue
                    ? new ColumnDefinition(col.Width.Value, GridUnitType.Pixel)
                    : new ColumnDefinition(1, GridUnitType.Star));
            }
        }
        return defs;
    }

    private void ComputeDisplayedRows()
    {
        _displayedRows.Clear();
        if (Rows is not { Count: > 0 } rows)
            return;

        _displayedRows.AddRange(rows);
        if (SortDirection == M3SortDirection.None || string.IsNullOrEmpty(SortColumnKey) || Columns is null)
            return;

        M3DataColumn? sortCol = null;
        foreach (var col in Columns)
        {
            if (string.Equals(col.Key, SortColumnKey, StringComparison.Ordinal))
            {
                sortCol = col;
                break;
            }
        }
        if (sortCol is null)
            return;

        int sign = SortDirection == M3SortDirection.Ascending ? 1 : -1;
        string key = sortCol.Key;
        bool numeric = sortCol.IsNumeric;

        _displayedRows.Sort((a, b) =>
        {
            string sa = a.Cells.TryGetValue(key, out var va) ? va : string.Empty;
            string sb = b.Cells.TryGetValue(key, out var vb) ? vb : string.Empty;

            if (numeric &&
                double.TryParse(sa.TrimEnd('%', ' '), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double na) &&
                double.TryParse(sb.TrimEnd('%', ' '), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double nb))
            {
                return na.CompareTo(nb) * sign;
            }

            return StringComparer.OrdinalIgnoreCase.Compare(sa, sb) * sign;
        });
    }

    private void RebuildAll()
    {
        ComputeDisplayedRows();
        BuildHeader();
        BuildRows();
        SyncSelectionVisuals();
        InvalidateMeasure();
    }

    private void BuildHeader()
    {
        foreach (Control existing in _headerGrid.Children)
        {
            if (!ReferenceEquals(existing, _selectAllHost))
                ClearBindingsRecursive(existing);
        }
        _headerGrid.Children.Clear();
        _headerGrid.ColumnDefinitions = BuildColumnDefinitions();
        _headerBar.Height = IsDense ? 42 : 48;

        int colIndex = 0;
        if (ShowCheckboxes)
        {
            Grid.SetColumn(_selectAllHost, colIndex++);
            _headerGrid.Children.Add(_selectAllHost);
        }

        if (Columns is not { } cols)
            return;

        foreach (var col in cols)
        {
            bool isSorted = string.Equals(col.Key, SortColumnKey, StringComparison.Ordinal) && SortDirection != M3SortDirection.None;
            var label = new TextBlock
            {
                Text = col.Header,
                FontSize = 12.5,
                FontWeight = FontWeight.SemiBold,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            M3BrushBind.SetResource(label, TextBlock.ForegroundProperty, this, isSorted ? "M3Primary" : "M3OnSurfaceVariant");

            var sortIcon = new M3Icon
            {
                Kind = SortDirection == M3SortDirection.Descending ? M3IconKind.ChevronDown : M3IconKind.ChevronUp,
                Size = 14,
                IsVisible = isSorted,
                VerticalAlignment = VerticalAlignment.Center
            };
            M3BrushBind.SetResource(sortIcon, M3Icon.ForegroundProperty, this, "M3Primary");

            var innerRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                HorizontalAlignment = col.IsNumeric ? HorizontalAlignment.Right : HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 0)
            };
            if (col.IsNumeric)
            {
                innerRow.Children.Add(sortIcon);
                innerRow.Children.Add(label);
            }
            else
            {
                innerRow.Children.Add(label);
                innerRow.Children.Add(sortIcon);
            }

            var stateLayer = M3StateLayerHelper.Create();
            M3BrushBind.SetResource(stateLayer, Border.BackgroundProperty, this, "M3OnSurface");

            var cell = new Border
            {
                Background = Brushes.Transparent,
                Cursor = col.IsSortable ? M3Cursors.Hand : M3Cursors.Default,
                Child = new Panel { Children = { stateLayer, innerRow } }
            };

            if (col.IsSortable)
            {
                string capturedKey = col.Key;
                cell.PointerEntered += (_, _) => stateLayer.Opacity = 0.08;
                cell.PointerExited += (_, _) => stateLayer.Opacity = 0.0;
                cell.PointerPressed += (_, e) =>
                {
                    if (!e.GetCurrentPoint(cell).Properties.IsLeftButtonPressed)
                        return;
                    SortBy(capturedKey);
                    e.Handled = true;
                };
            }

            Grid.SetColumn(cell, colIndex++);
            _headerGrid.Children.Add(cell);
        }
    }

    private void BuildRows()
    {
        foreach (Control existing in _rowsHost.Children)
            ClearBindingsRecursive(existing);
        _rowsHost.Children.Clear();
        _rowVisuals.Clear();

        if (_displayedRows.Count == 0)
            return;

        double rowHeight = IsDense ? 40 : 48;
        var cols = Columns;

        for (int r = 0; r < _displayedRows.Count; r++)
        {
            var row = _displayedRows[r];
            var rowGrid = new Grid { ColumnDefinitions = BuildColumnDefinitions() };

            var checkBox = new M3Checkbox
            {
                IsChecked = _selectedRows.Contains(row),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            checkBox.PropertyChanged += (_, e) =>
            {
                if (_suppressRowChecks || e.Property != M3Checkbox.IsCheckedProperty)
                    return;
                ToggleRowSelection(row);
            };

            int colIndex = 0;
            if (ShowCheckboxes)
            {
                var checkCell = new Border
                {
                    Width = 48,
                    VerticalAlignment = VerticalAlignment.Stretch,
                    Child = checkBox
                };
                Grid.SetColumn(checkCell, colIndex++);
                rowGrid.Children.Add(checkCell);
            }

            if (cols is not null)
            {
                foreach (var col in cols)
                {
                    string val = row.Cells.TryGetValue(col.Key, out var raw) ? raw : string.Empty;
                    var tb = new TextBlock
                    {
                        Text = val,
                        FontSize = IsDense ? 13 : 13.5,
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = col.IsNumeric ? HorizontalAlignment.Right : HorizontalAlignment.Left,
                        TextTrimming = TextTrimming.CharacterEllipsis,
                        Margin = new Thickness(12, 0)
                    };
                    M3BrushBind.SetResource(tb, TextBlock.ForegroundProperty, this, "M3OnSurface");
                    Grid.SetColumn(tb, colIndex++);
                    rowGrid.Children.Add(tb);
                }
            }

            var stateLayer = M3StateLayerHelper.Create();
            M3BrushBind.SetResource(stateLayer, Border.BackgroundProperty, this, "M3OnSurface");

            var ripple = new M3RippleLayer();
            M3BrushBind.SetResource(ripple, M3RippleLayer.RippleBrushProperty, this, "M3OnSurface");

            var rowBorder = new Border
            {
                Height = rowHeight,
                Background = Brushes.Transparent,
                Cursor = M3Cursors.Hand,
                ClipToBounds = true,
                Child = new Panel { Children = { stateLayer, ripple, rowGrid } }
            };
            ripple.HostControl = rowBorder;

            rowBorder.PointerEntered += (_, _) => stateLayer.Opacity = 0.08;
            rowBorder.PointerExited += (_, _) => stateLayer.Opacity = 0.0;
            rowBorder.PointerPressed += (_, e) =>
            {
                if (e.Handled || !e.GetCurrentPoint(rowBorder).Properties.IsLeftButtonPressed)
                    return;
                if (ShowCheckboxes)
                    ToggleRowSelection(row);
                RowClicked?.Invoke(this, row);
            };

            _rowVisuals.Add((row, rowBorder, checkBox));
            _rowsHost.Children.Add(rowBorder);

            if (r < _displayedRows.Count - 1)
                _rowsHost.Children.Add(new M3Divider());
        }
    }

    private void SyncSelectionVisuals()
    {
        _suppressRowChecks = true;
        foreach (var (row, root, box) in _rowVisuals)
        {
            bool selected = _selectedRows.Contains(row);
            M3BrushBind.SetResource(root, Border.BackgroundProperty, this, selected ? "M3SecondaryContainer" : null, Brushes.Transparent);
            if (box.IsChecked != selected)
                box.IsChecked = selected;
        }
        _suppressRowChecks = false;

        _suppressHeaderCheck = true;
        int total = Rows?.Count ?? 0;
        int selectedCount = _selectedRows.Count;
        _selectAllBox.IsChecked = (total > 0 && selectedCount >= total)
            ? true
            : (selectedCount > 0 ? null : false);
        _suppressHeaderCheck = false;
    }
}
