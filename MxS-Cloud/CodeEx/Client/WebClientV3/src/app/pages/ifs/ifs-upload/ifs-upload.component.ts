import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { NzUploadModule, NzUploadFile } from 'ng-zorro-antd/upload';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzNotificationService } from 'ng-zorro-antd/notification';
import * as XLSX from 'xlsx';
import { IfsPreviewData, IfsMwdStation, IfsCiReading, IfsParameters } from 'src/app/models/Ifs/IfsModels';

declare function loadingServiceShow(zindex, id, flag, msg);
declare function loadingServiceHide(id);

@Component({
  selector: 'app-ifs-upload',
  standalone: true,
  imports: [CommonModule, NzUploadModule, NzButtonModule, NzIconModule],
  templateUrl: './ifs-upload.component.html',
  styleUrl: './ifs-upload.component.less'
})
export class IfsUploadComponent {

  @Output() fileSelected = new EventEmitter<{ file: File; preview: IfsPreviewData }>();

  acceptedExtensions = '.xlsx,.xlsm,.xlam';

  constructor(private _notification: NzNotificationService) {}

  beforeUpload = (file: NzUploadFile): boolean => {
    const rawFile = file as any;
    this.parseExcelFile(rawFile);
    return false; // prevent auto upload
  };

  private parseExcelFile(file: File): void {
    loadingServiceShow(10000, 'ifsFileParse', true, 'Reading file...');
    const reader = new FileReader();
    reader.onload = (e: ProgressEvent<FileReader>) => {
      try {
        const data = new Uint8Array(e.target!.result as ArrayBuffer);
        const workbook = XLSX.read(data, { type: 'array' });
        const sheet = workbook.Sheets[workbook.SheetNames[0]];

        if (!sheet) {
          loadingServiceHide('ifsFileParse');
          this._notification.error('IFS', 'No worksheet found in the uploaded file');
          return;
        }

        // Read parameters from row 2 (0-indexed row 1)
        const parameters: IfsParameters = {
          incDiffLimit: this.getCellNumber(sheet, 'A2'),
          depthIncrement: this.getCellNumber(sheet, 'C2'),
          minNMeas: this.getCellNumber(sheet, 'E2'),
          startDepth: this.getCellNumber(sheet, 'G2'),
        };

        if (!parameters.incDiffLimit || !parameters.depthIncrement || !parameters.minNMeas || !parameters.startDepth) {
          loadingServiceHide('ifsFileParse');
          this._notification.error('IFS', 'Missing required parameters in row 2 (IncDiffLimit, DepthIncrement, Min nMeas, StartDepth)');
          return;
        }

        // Read MWD data (cols A-C, starting row 6)
        const mwdData: IfsMwdStation[] = [];
        const ciData: IfsCiReading[] = [];
        const range = XLSX.utils.decode_range(sheet['!ref'] || 'A1');
        const lastRow = range.e.r;

        for (let row = 5; row <= lastRow; row++) { // 0-indexed, row 6 = index 5
          const mwdDepth = this.getCellNumberByRC(sheet, row, 0); // Col A
          const mwdInc = this.getCellNumberByRC(sheet, row, 1);   // Col B
          const mwdAz = this.getCellNumberByRC(sheet, row, 2);    // Col C

          if (mwdDepth != null && mwdInc != null) {
            mwdData.push({ Depth: mwdDepth, Inc: mwdInc, Az: mwdAz ?? 0, IsDefinitive: false });
          }

          const ciDepth = this.getCellNumberByRC(sheet, row, 4);  // Col E
          const ciInc = this.getCellNumberByRC(sheet, row, 5);    // Col F

          if (ciDepth != null && ciInc != null) {
            ciData.push({ depth: ciDepth, inc: ciInc });
          }
        }

        if (mwdData.length === 0 && ciData.length === 0) {
          loadingServiceHide('ifsFileParse');
          this._notification.error('IFS', 'No MWD or CI data found in the file starting at row 6');
          return;
        }

        const preview: IfsPreviewData = {
          parameters,
          mwdData,
          ciData,
          fileName: file.name
        };

        loadingServiceHide('ifsFileParse');
        this.fileSelected.emit({ file, preview });
      } catch (err) {
        loadingServiceHide('ifsFileParse');
        this._notification.error('IFS', 'Failed to parse Excel file');
      }
    };
    reader.readAsArrayBuffer(file);
  }

  private getCellNumber(sheet: XLSX.WorkSheet, cellRef: string): number | null {
    const cell = sheet[cellRef];
    if (!cell) return null;
    const val = Number(cell.v);
    return isNaN(val) ? null : val;
  }

  private getCellNumberByRC(sheet: XLSX.WorkSheet, row: number, col: number): number | null {
    const cellRef = XLSX.utils.encode_cell({ r: row, c: col });
    return this.getCellNumber(sheet, cellRef);
  }
}
