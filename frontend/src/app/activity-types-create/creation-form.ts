import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Cycling } from './cycling/cycling';
import { Running } from './running/running';
import { StrengthExercises } from './strength-exercises/strength-exercises';
import { Swimming } from './swimming/swimming';
import { Yoga } from './yoga/yoga';
import { ActivityType, AppActions, mockUserId } from '../../enum/app.enum';
import { ActivityTypeDto } from '../side-dashboard/dto/activity.dto';
import { HttpActivitesService } from '../../services/http.activites.service';
import { DatePipe } from '@angular/common';
import { CommunicationService } from '../../services/component.communication';

@Component({
  selector: 'app-creation-form',
  imports: [Cycling, Running, Swimming, StrengthExercises, Yoga],
  providers: [DatePipe],
  templateUrl: './creation-form.html',
  styleUrl: './creation-form.scss',
})
export class CreationForm {

  constructor(
    private readonly datePipe: DatePipe,
    private readonly httpActivites: HttpActivitesService,
    private readonly communication: CommunicationService,
  ) {}

  selectedActivity: ActivityType = ActivityType.Running;

  currentBody: any = null;
  isFormValid: boolean = false;

  @Input() types!: ActivityTypeDto[];
  @Input() pickedDate!: Date;

  @Output()
  closeCreation = new EventEmitter<void>();

  get ActivityType() {
    return ActivityType;
  }

  onActivityTypeSelected(target: any) {
    this.selectedActivity = Number(target.value);
    this.currentBody = null;
    this.isFormValid = false;
  }

  onChildChanged(event: { body: any; isValid: boolean }) {
    this.currentBody = {
      ...event.body,
      date: this.formatSpecificDate(this.pickedDate),
      userId: mockUserId
    };

    this.isFormValid = event.isValid;
  }

  post() {
    if (!this.isFormValid || !this.currentBody) {
      return;
    }

    const activityName = this.types
      .find(type => type.id === this.selectedActivity)
      ?.name;

    if (!activityName) return;

    this.httpActivites
      .postActivity(activityName, this.currentBody)
      .subscribe(() => {
        this.communication.send(AppActions.Data_Update, {});
        this.closeCreation.emit();
      });
  }

  formatSpecificDate(date: Date): string | null {
    return this.datePipe.transform(date, 'yyyy-MM-dd');
  }
}