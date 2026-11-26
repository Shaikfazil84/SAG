import { CommonModule } from '@angular/common';
import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTransferModule, TransferChange, TransferItem } from 'ng-zorro-antd/transfer';
import { ThreeMWDUsersResults } from 'src/app/models/3MWDUsersResults';
import { ResultObject } from 'src/app/models/ResultObject';
import { CommunicationService } from 'src/app/services/communication.service';
import { InternalUserCommonService } from 'src/app/services/internal-user-common.service';

@Component({
  selector: 'app-user-list-template',
  standalone: true,
  imports: [CommonModule,NzTableModule,NzTransferModule,NzSwitchModule,FormsModule,NzInputModule,NzIconModule,NzButtonModule],
  templateUrl: './user-list-template.component.html',
  styleUrls: ['./user-list-template.component.less']
})
export class UserListTemplateComponent implements OnInit, OnChanges {

  @Input() modalVisible: boolean = false;
  
  public usersList: TransferItem[] = [];
  public $asTransferItems = (data: unknown): TransferItem[] => data as TransferItem[];
  public disabled = false;
  public showSearch = false;
  public threeMWDResults: Array<ThreeMWDUsersResults> = new Array<ThreeMWDUsersResults>;
  public activeUserList : any;
  public searchText: any;
  public filteredUsersList: TransferItem[] = [];
  private initiallyMappedUserIds: Set<string> = new Set();

  constructor(
    private _communicationService: CommunicationService,
    public _internalUserCommonService : InternalUserCommonService
    ) {}

  ngOnInit(): void {
    this._communicationService.getAll3MWDUsers().subscribe((data: ResultObject) => {
      this.threeMWDResults = data.Data;
      if (this.threeMWDResults.length > 0 || this.threeMWDResults) {
        for (let i = 0; i < this.threeMWDResults.length; i++) {
          this.usersList.push({
            key: i.toString(),
            title: this.threeMWDResults[i].FirstName,
            email: this.threeMWDResults[i].Email,
            firstName: this.threeMWDResults[i].FirstName,
            id: this.threeMWDResults[i].Id,
            isActive: this.threeMWDResults[i].IsActive,
            lastEditedBy: this.threeMWDResults[i].LastEditedBy,
            lastEditedTime: this.threeMWDResults[i].LastEditedTime,
            lastLoginDate: this.threeMWDResults[i].LastLoginDate,
            lastName: this.threeMWDResults[i].LastName,
            networkId: this.threeMWDResults[i].NetworkId,
            state: this.threeMWDResults[i].State,
            status: this.threeMWDResults[i].Status,
            userType: this.threeMWDResults[i].UserType,
            createdBy: this.threeMWDResults[i].CreatedBy,
            createdTime: this.threeMWDResults[i].CreatedTime,
          })
          this.filteredUsersList = [...this.usersList];
        }
        // Initialize the state
        this.resetInitialState();
      }
    })
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['modalVisible'] && changes['modalVisible'].currentValue === true) {
      // Reset state when modal becomes visible
      if (this.usersList.length > 0) {
        this.resetInitialState();
      }
    }
  }

  // Shrivatsa - To Do Refactor with better concept //
  change(ret: TransferChange): void {
    const listKeys = ret.list.map(l => l['key']);
    const hasOwnKey = (e: TransferItem): boolean => e.hasOwnProperty('key');

    if (this.usersList) {
      this.usersList = this.usersList.map(e => {
        if (listKeys.includes(e['key']) && hasOwnKey(e)) {
          if (ret.to === 'left') {
            const index = this._internalUserCommonService.selectedUsersListForAssignment.findIndex(x => x.id == e['id']);
            if (index > -1) {
              this._internalUserCommonService.selectedUsersListForAssignment.splice(index, 1);
            }
            delete e.hide;
          } else if (ret.to === 'right') {
            const index = this._internalUserCommonService.selectedUsersListForAssignment.findIndex(x => x.id == e['id']);
            if (index === -1) {
              const existingIndex = ret.list.findIndex(item => item['id'] == e['id']);
              if (existingIndex > -1) {
                this._internalUserCommonService.selectedUsersListForAssignment.push(ret.list[existingIndex]);
              }
            }
            e.hide = false;
          }
        }
        return e;
      });
    }
    // Check if current state differs from initial state
    const currentlyMappedUserIds = new Set(this._internalUserCommonService.selectedUsersListForAssignment.map(user => user.id));
    const hasChanges = !this.setsAreEqual(this.initiallyMappedUserIds, currentlyMappedUserIds);
    this._internalUserCommonService.triggerEventFrom3MWDTransfer.emit(hasChanges);
  }

  public search(): void {
    this.usersList = this.filteredUsersList.map(user => {
      if (!user.direction || user.direction === 'left') {
        const lowerCaseSearchQuery = this.searchText?.trim().toLowerCase();
        const isMatch =
          user['firstName']?.toLowerCase().includes(lowerCaseSearchQuery) ||
          user['lastName']?.toLowerCase().includes(lowerCaseSearchQuery) ||
          user['email']?.toLowerCase().includes(lowerCaseSearchQuery);
        return isMatch ? user : { ...user, hide: true }; 
      }
      return user;
    });
  }
  
  public onPaste(event: ClipboardEvent): void {
    const pastedText = event.clipboardData?.getData('text');
    this.searchText = pastedText;
    this.search();  
    event.preventDefault();
  }

  
  public selected3MWDTemplate: ThreeMWDUsersResults[] = [];
  public lastSelectedRow: number | null = null;

  public isSelected(rowData: any): boolean {
    return this.selected3MWDTemplate.includes(rowData);
  }

  public onSelectRow(event: MouseEvent, rowData: any, rowIndex: number): void {
    if (!(event.ctrlKey || event.shiftKey)) {
      this.clearSelection();
    }
    this.clearSelection();
    this.selected3MWDTemplate.push(rowData);
    this.lastSelectedRow = rowIndex;
  }


  public clearSelection(): void {
    this.selected3MWDTemplate = [];
    this.lastSelectedRow = null;
  }

  private setsAreEqual(set1: Set<string>, set2: Set<string>): boolean {
    if (set1.size !== set2.size) {
      return false;
    }
    for (const item of set1) {
      if (!set2.has(item)) {
        return false;
      }
    }
    return true;
  }

  public resetInitialState(): void {
    // Clear previous state
    this.initiallyMappedUserIds.clear();
    this._internalUserCommonService.selectedUsersListForAssignment = [];
    
    // Reset user directions
    this.usersList.forEach(user => {
      delete user.direction;
    });
    
    // Re-initialize mapped users based on current server data
    const mappedUsers = this._internalUserCommonService?.selectedWellDataForInternalUser?.MappedAppUsers;
    if (mappedUsers && mappedUsers.length > 0) {
      mappedUsers.forEach(mappedUser => {
        const userIndex = this.usersList.findIndex(x => x['email'] === mappedUser.Email);
        if (userIndex > -1) {
          // Set direction to right
          this.usersList[userIndex].direction = 'right';
          // Add to selectedUsersListForAssignment
          this._internalUserCommonService.selectedUsersListForAssignment.push(this.usersList[userIndex]);
          // Track initially mapped user IDs
          this.initiallyMappedUserIds.add(this.usersList[userIndex]['id']);
        }
      });
    }
    
    // Initialize OK button state - disabled by default since no changes made yet
    this._internalUserCommonService.triggerEventFrom3MWDTransfer.emit(false);
  }

}