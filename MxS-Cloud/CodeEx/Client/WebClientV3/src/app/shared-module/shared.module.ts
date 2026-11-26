import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgZorroAntdModule } from './ng-zorro-antd.module';
import { EnumKeyValueListPipe } from '../pipes/enum-key-value.pipe';

// @NgModule({
//   declarations: [
  
//   ],
//   imports: [
//     CommonModule,
//     NgZorroAntdModule,
//     FormsModule,
//     ReactiveFormsModule,
//   ],
//   exports: [
//     NgZorroAntdModule,
//     NzColorPickerModule ,
//     FormsModule,
//     ReactiveFormsModule,
//     EnumKeyValueListPipe,
//     DateFormatPipe,
//     FormattedValuePipe,
//   ],
//   providers: [{ provide: NZ_I18N, useValue: en_US }]
// })
// export class SharedModule {}



// Export NgZorro modules, Angular's CommonModule, and custom pipes
export const SharedModule = [
  CommonModule,
  NgZorroAntdModule,
  FormsModule,
  ReactiveFormsModule,
  FormsModule,
  EnumKeyValueListPipe,
];
