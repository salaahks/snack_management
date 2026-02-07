import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SmsService {
  private baseUrl = 'http://localhost:9000/api/sms'; 

  constructor(private http: HttpClient) {}

  sendSms(phoneNumber: string, message: string): Observable<any> {
    const smsRequest = { phoneNumber, message };
    return this.http.post(`${this.baseUrl}/send`, smsRequest);
  }
}
