import { Component, EventEmitter, Input, OnChanges, OnInit, Output, SimpleChanges } from '@angular/core';
import { ActivityDto, ActivityResponse, ActivityTypeDto } from './dto/activity.dto';
import { HttpActivitesService } from '../../services/http.activites.service';
import { ActivityType, AppActions, TargetType } from '../../enum/app.enum';
import { FormsModule } from '@angular/forms';
import { CreationForm } from '../activity-types-create/creation-form';
import { DatePipe } from '@angular/common';
import { TargetTypeOprionsService } from '../../services/target.type.options.service';
import { CommunicationService } from '../../services/component.communication';

@Component({
  selector: 'app-side-dashboard',
  imports: [CreationForm, FormsModule],
  providers: [DatePipe, TargetTypeOprionsService],
  templateUrl: './side-dashboard.html',
  styleUrl: './side-dashboard.scss',
})
export class SideDashboard implements OnChanges {
  deleteActivity(activityName: string, activityId: number) {
    this.httpActivites.deleteActivity(activityName, activityId).subscribe(() => {
      this.communication.send(AppActions.Data_Update, {})
    })
  }

  constructor(
    private readonly datePipe: DatePipe,
    private readonly httpActivites: HttpActivitesService,
    private readonly targetTypeOptions: TargetTypeOprionsService,
    private readonly communication: CommunicationService,
  ) { }
  ngOnChanges(changes: SimpleChanges): void {
    console.log(this.userActivitesAll)
    if (this.pickedDate) {
      this.userDateActivites = this.userActivitesAll.filter((val) => {
        console.log(val.activityType)
        const date1 = new Date(val.date);
        return +date1 == +this.pickedDate
      })
      console.log(this.types, this.userDateActivites)
      this.types.forEach((type) => {
        this.typesDict[type.id] = {
          name: type.name,
          alias: type.alias
        }
      })
    }
  }

  get targetOptions() {
    return this.targetTypeOptions.options
  }

  get TargetType() {
    return TargetType
  }

  typesDict: any = {}
  @Input()
  types!: ActivityTypeDto[]
  @Input()
  userActivitesAll: ActivityResponse[] = []
  userDateActivites: ActivityResponse[] = []
  @Input()
  pickedDate!: Date

  createWindow!: boolean

  formatSpecificDate(date: Date): string | null {
    return this.datePipe.transform(date, 'yyyy-MM-dd');
  }

  editingActivityId?: number;
  editingStatus: {
    actualDistanceKm?: number;
    actualDurationMinutes?: number;
    actualRepetitions?: number;
  } = {};

  startEditingStatus(activity: ActivityResponse) {
    this.editingActivityId = activity.id;

    switch (activity.goalType) {
      case TargetType.Distance:
        this.editingField = 'actualDistanceKm';
        this.editingValue = activity.actualDistanceKm ?? 0;
        break;
      case TargetType.Duration:
        this.editingField = 'actualDurationMinutes';
        this.editingValue = activity.actualDurationMinutes ?? 0;
        break;
      case TargetType.Repetition:
        this.editingField = 'actualRepetitions';
        this.editingValue = activity.actualRepetitions ?? 0;
        break;
      default:
        this.editingActivityId = undefined;
        this.editingField = undefined;
        this.editingValue = undefined;
        break;
    }
  }
  saveStatus(activity: ActivityResponse) {
    if (!this.editingField) return;

    const update: Partial<ActivityResponse> = {
      [this.editingField]: this.editingValue
    };

    const activityName = this.typesDict[activity.activityType].name;

    this.httpActivites.updateActivity(activityName, activity.id, update)
      .subscribe(() => {
        (activity as any)[this.editingField!] = this.editingValue;
        this.cancelEditing();
      });
  }

  cancelEditing() {
    this.editingActivityId = undefined;
    this.editingField = undefined;
    this.editingValue = undefined;
  }

  editingField?: 'actualDistanceKm' | 'actualDurationMinutes' | 'actualRepetitions';
  editingValue?: number;
}
