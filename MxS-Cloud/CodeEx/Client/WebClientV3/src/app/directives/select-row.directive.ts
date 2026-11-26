import { Directive, ElementRef, EventEmitter, HostListener, Input, Output, Renderer2, AfterViewInit } from '@angular/core';

@Directive({
  selector: '[appSelectableRow]',
  standalone: true
})
export class SelectableRowDirective implements AfterViewInit {
  @Input() appSelectableRow: { data: any; index: number };
  @Input() allowMultipleSelection: boolean = true;
  @Output() rowSelected = new EventEmitter<any>();
  static selectedRows: { data: any; el: ElementRef; index: number }[] = [];
  static lastSelectedIndex: number | null = null;
  static allRowData: { data: any; index: number; el: ElementRef }[] = [];

  constructor(private el: ElementRef, private renderer: Renderer2) {}

  ngAfterViewInit() {
    if (this.appSelectableRow) {
      SelectableRowDirective.allRowData.push({
        data: this.appSelectableRow.data,
        index: this.appSelectableRow.index,
        el: this.el
      });
    }
    if (SelectableRowDirective.selectedRows.length === 0) {
      this.addRowToSelection(this.appSelectableRow.index, this.appSelectableRow.data, this.el.nativeElement);
      this.applySelectedClass();
      this.rowSelected.emit({ data: SelectableRowDirective.selectedRows.map(row => row.data) });
    }
  }

  @HostListener('click', ['$event.ctrlKey', '$event.shiftKey'])
  @HostListener('contextmenu', ['$event.ctrlKey', '$event.shiftKey', '$event'])
  onClickOrRightClick(ctrlKey: boolean, shiftKey: boolean, event?: MouseEvent) {
    if (event) event.preventDefault();
    const rowIndex = this.appSelectableRow.index;
    if (this.allowMultipleSelection) {
      if (shiftKey && SelectableRowDirective.lastSelectedIndex !== null) {
        this.selectRange(SelectableRowDirective.lastSelectedIndex, rowIndex);
      } else if (ctrlKey) {
        this.toggleSelection(rowIndex, this.appSelectableRow.data);
        SelectableRowDirective.lastSelectedIndex = rowIndex;
      } else {
        this.resetSelection();
        this.addRowToSelection(rowIndex, this.appSelectableRow.data, this.el.nativeElement);
        SelectableRowDirective.lastSelectedIndex = rowIndex;
      }
    } else {
      this.resetSelection();
      this.addRowToSelection(rowIndex, this.appSelectableRow.data, this.el.nativeElement);
    }
    this.applySelectedClass();
    this.rowSelected.emit({ data: SelectableRowDirective.selectedRows.map(row => row.data) });
  }

  private toggleSelection(rowIndex: number, rowData: any) {
    if (!this.isAlreadySelected(rowIndex)) {
      this.addRowToSelection(rowIndex, rowData, this.el.nativeElement);
    }
  }

  private isAlreadySelected(rowIndex: number): boolean {
    return SelectableRowDirective.selectedRows.some(row => row.index === rowIndex);
  }
  
  private selectRange(startIndex: number, endIndex: number) {
    const [start, end] = [Math.min(startIndex, endIndex), Math.max(startIndex, endIndex)];
  
    // Clear any previous selections to avoid conflicts in range selection
    this.resetSelection();
  
    // Select all rows within the range
    SelectableRowDirective.allRowData
      .filter(row => row.index >= start && row.index <= end)
      .forEach(row => this.addRowToSelection(row.index, row.data, row.el.nativeElement));
  
    SelectableRowDirective.lastSelectedIndex = endIndex;
  }
  
  
  

  private addRowToSelection(rowIndex: number, rowData: any, element: any) {
    SelectableRowDirective.selectedRows.push({
      data: rowData,
      el: new ElementRef(element),
      index: rowIndex
    });
  }

 

  private resetSelection() {
    SelectableRowDirective.selectedRows.forEach(row => {
      this.renderer.removeClass(row.el.nativeElement, 'selected');
    });
    SelectableRowDirective.selectedRows = [];
  }

  private applySelectedClass() {
    SelectableRowDirective.selectedRows.forEach(row => {
      this.renderer.addClass(row.el.nativeElement, 'selected');
    });
  }
}
