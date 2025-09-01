import { Component, OnInit } from '@angular/core';
import { EmployeeService } from './EmployeePayroll.service';
import { Employee } from './model/mdlEmployeePayroll';

@Component({
  selector: 'app-employee-payroll',
  templateUrl: './EmployeePayroll.html',
  styleUrls: ['./EmployeePayroll.css']
})
export class EmployeePayrollComponent implements OnInit {
  employees: Employee[] = [];
  newEmployee: Employee = { id: 0, name: '', gender: '', department: '', salary: 0, startDate: '' };

  constructor(private employeeService: EmployeeService) {}

  ngOnInit(): void {
    this.loadEmployees();
  }

  loadEmployees(): void {
    this.employeeService.getAll().subscribe(data => this.employees = data);
  }

  addEmployee(): void {
    this.employeeService.create(this.newEmployee).subscribe(() => {
      this.loadEmployees();
      this.newEmployee = { id: 0, name: '', gender: '', department: '', salary: 0, startDate: '' };
    });
  }

  updateEmployee(emp: Employee): void {
    this.employeeService.update(emp.id, emp).subscribe(() => this.loadEmployees());
  }

  deleteEmployee(id: number): void {
    this.employeeService.delete(id).subscribe(() => this.loadEmployees());
  }
}
