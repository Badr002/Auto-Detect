import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface Bug {
  bugId: string;
  title: string;
  description: string;
  severity: string;
  status: string;
  createdAt: string;
}

interface Ticket {
  ticketId: string;
  ticketNumber: string;
  title: string;
  status: string;
  priority: string;
  createdAt: string;
}

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {
  title = 'Auto-Detect Dashboard';
  
  bugs: Bug[] = [];
  tickets: Ticket[] = [];
  apiHealth: any = null;
  
  activeTab = 'dashboard';
  showBugForm = false;
  showTicketForm = false;
  
  stats = {
    totalBugs: 0,
    criticalBugs: 0,
    totalTickets: 0,
    openTickets: 0,
    weeklyBugs: 0,
    weeklyTickets: 0
  };
  
  newBug = {
    title: '',
    description: '',
    severity: 'Medium'
  };
  
  newTicket = {
    title: '',
    description: '',
    priority: 'Normal'
  };

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.loadBugs();
    this.loadTickets();
    this.checkApiHealth();
  }

  setActiveTab(tab: string) {
    this.activeTab = tab;
    this.showBugForm = false;
    this.showTicketForm = false;
  }

  loadBugs() {
    this.http.get<any>('http://localhost:5000/api/bugs')
      .subscribe(
        (response) => {
          this.bugs = response.data || [];
          this.calculateStats();
        },
        (error) => {
          console.error('Error loading bugs:', error);
          this.bugs = [];
        }
      );
  }

  loadTickets() {
    this.http.get<any>('http://localhost:5000/api/tickets')
      .subscribe(
        (response) => {
          this.tickets = response.data || [];
          this.calculateStats();
        },
        (error) => {
          console.error('Error loading tickets:', error);
          this.tickets = [];
        }
      );
  }

  calculateStats() {
    this.stats.totalBugs = this.bugs.length;
    this.stats.criticalBugs = this.bugs.filter(b => b.severity === 'Critical').length;
    this.stats.totalTickets = this.tickets.length;
    this.stats.openTickets = this.tickets.filter(t => t.status === 'Open').length;
  }

  checkApiHealth() {
    this.http.get<any>('http://localhost:5000/health')
      .subscribe(
        (response) => {
          this.apiHealth = response;
        },
        (error) => {
          console.error('API health check failed:', error);
        }
      );
  }

  submitBug() {
    if (!this.newBug.title || !this.newBug.description) {
      alert('Please fill in all fields');
      return;
    }

    const bugData = {
      title: this.newBug.title,
      description: this.newBug.description,
      severity: this.newBug.severity
    };

    this.http.post('http://localhost:5000/api/bugs', bugData)
      .subscribe(
        (response) => {
          alert('Bug reported successfully!');
          this.showBugForm = false;
          this.newBug = { title: '', description: '', severity: 'Medium' };
          this.loadBugs();
        },
        (error) => {
          console.error('Error reporting bug:', error);
          alert('Error reporting bug. Please try again.');
        }
      );
  }

  submitTicket() {
    if (!this.newTicket.title || !this.newTicket.description) {
      alert('Please fill in all fields');
      return;
    }

    const ticketData = {
      title: this.newTicket.title,
      description: this.newTicket.description,
      priority: this.newTicket.priority
    };

    this.http.post('http://localhost:5000/api/tickets', ticketData)
      .subscribe(
        (response) => {
          alert('Ticket created successfully!');
          this.showTicketForm = false;
          this.newTicket = { title: '', description: '', priority: 'Normal' };
          this.loadTickets();
        },
        (error) => {
          console.error('Error creating ticket:', error);
          alert('Error creating ticket. Please try again.');
        }
      );
  }

  getSeverityColor(severity: string): string {
    const colors: any = {
      'Critical': '#ff4757',
      'High': '#ffa502',
      'Medium': '#ffc107',
      'Low': '#2ed573'
    };
    return colors[severity] || '#6c757d';
  }

  getPriorityColor(priority: string): string {
    const colors: any = {
      'High': '#ff4757',
      'Normal': '#0dcaf0',
      'Low': '#6c757d'
    };
    return colors[priority] || '#6c757d';
  }

  getStatusIcon(status: string): string {
    const icons: any = {
      'Open': '📂',
      'New': '✨',
      'Assigned': '👤',
      'In Progress': '⚙️',
      'Closed': '✅',
      'Resolved': '✅'
    };
    return icons[status] || '📌';
  }
}
