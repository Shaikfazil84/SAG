import { Injectable } from "@angular/core";

@Injectable({ providedIn: 'root' })
export class ContextMenuService {
  showMenu = false;
  menuPosition = { x: 0, y: 0 };
  selectedWell: any[] = [];

  openMenu(event: MouseEvent) {
    event?.preventDefault();
    let posX = event?.clientX;
    let posY = event?.clientY;
    const menuWidth = 200;
    const menuHeight = 380;
    const screenWidth = window.innerWidth;
    const screenHeight = window.innerHeight;
    
    if (posX + menuWidth > screenWidth) {
      posX = screenWidth - menuWidth;
    }
    
    if (posY + menuHeight > screenHeight) {
      posY = screenHeight - menuHeight;
    }
    
    this.showMenu = true;
    this.menuPosition = { x: posX, y: posY };
  }

  closeMenu() {
    this.showMenu = false;
  }

  selectRow(event: MouseEvent, rowData: any, rowIndex: number, filteredWellList: any[], defaultSelected: any[] = []) {
    const isDefaultSelected = defaultSelected.includes(rowData);
  
    if (!(event.ctrlKey || event.shiftKey)) {
      this.selectedWell = isDefaultSelected ? [...defaultSelected] : [rowData];
    } else if (event.ctrlKey) {
      const index = this.selectedWell.indexOf(rowData);
  
      // Only allow removal if it's not part of the default selection
      if (index > -1 && !isDefaultSelected) {
        this.selectedWell.splice(index, 1);
      } else if (index === -1) {
        this.selectedWell.push(rowData);
      }
    } else if (event.shiftKey) {
      const lastIndex = filteredWellList.indexOf(this.selectedWell[this.selectedWell.length - 1]);
      const [start, end] = [rowIndex, lastIndex].sort((a, b) => a - b);
      // for (let i = start; i <= end; i++) {
      //   if (!this.selectedWell.includes(filteredWellList[i])) {
      //     this.selectedWell.push(filteredWellList[i]);
      //   }
      // }
      const rangeSelection = filteredWellList.slice(start, end + 1);
      rangeSelection.forEach((item) => {
        if (!this.selectedWell.some((selected) => selected === item)) {
          this.selectedWell.push(item);
        }
      });
    }
      this.selectedWell = [...new Set([...defaultSelected, ...this.selectedWell.filter(item => item !== undefined)])];
      this.showMenu = false;

  }
  

  getSelectedData() {
    return this.selectedWell;
  }
}
