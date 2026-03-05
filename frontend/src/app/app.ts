import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommunicationService } from '../services/component.communication';
import { HttpActivitesService } from '../services/http.activites.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  providers: [CommunicationService, HttpActivitesService],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected title = 'sport-activites';
}
