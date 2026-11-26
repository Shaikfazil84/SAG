import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { NZ_I18N, en_US } from 'ng-zorro-antd/i18n';
import { HttpClientModule } from '@angular/common/http';
import { NgZorroAntdModule } from './ng-zorro-antd.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { EnumKeyValueListPipe } from '../pipes/enum-key-value.pipe';




@NgModule({
  declarations: [
    EnumKeyValueListPipe
  ],
  imports: [    
    CommonModule,
    HttpClientModule,
    ReactiveFormsModule,
    FormsModule,
    NgZorroAntdModule,
    ReactiveFormsModule,
    FormsModule,
  ],
  exports: [
    NgZorroAntdModule,
    ReactiveFormsModule,
    FormsModule,
    EnumKeyValueListPipe
  ],
  providers: [{ provide: NZ_I18N, useValue: en_US }, DatePipe]
})
export class SharedModule {}
