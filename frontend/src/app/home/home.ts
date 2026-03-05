import { Component, OnInit } from '@angular/core';
import { CalendarPick } from "../calendar-pick/calendar-pick";
import { SideDashboard } from "../side-dashboard/side-dashboard";
import { HttpActivitesService } from '../../services/http.activites.service';
import { ActivityResponse, ActivityTypeDto } from '../side-dashboard/dto/activity.dto';
import { CommunicationService } from '../../services/component.communication';
import { AppActions } from '../../enum/app.enum';

@Component({
  selector: 'app-home',
  imports: [CalendarPick, SideDashboard],
  templateUrl: './home.html',
  styleUrl: './home.scss',
})
export class Home implements OnInit {
  constructor(
    private readonly communication: CommunicationService,
    private readonly httpActivites: HttpActivitesService
  ) { }
  types!: ActivityTypeDto[]
  activites: ActivityResponse[] = []
  ngOnInit(): void {
    this.httpActivites.getTypes().subscribe((types: ActivityTypeDto[]) => {
      this.types = types
      console.log(types)
    })
    this.updateUserActivites()
    this.communication.listen(AppActions.Data_Update).subscribe(() =>
      this.updateUserActivites()
    )
  }

  updateUserActivites() {
    this.httpActivites.getUserActivites().subscribe((res) => this.activites = res)
  }



  pickedDate: Date | undefined

}
