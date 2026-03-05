import { Component, EventEmitter, Output } from '@angular/core';
import { TargetType } from '../../../enum/app.enum';
import { FormsModule } from '@angular/forms';
import { RunningCreateDto } from './dto/running.dto';
import { TargetTypeOprionsService } from '../../../services/target.type.options.service';

@Component({
  selector: 'app-running',
  imports: [FormsModule],
  templateUrl: './running.html',
  styleUrls: ['../creation-form.scss'],
})
export class Running {

  constructor(
    private readonly targetTypeOptions: TargetTypeOprionsService
  ) {}

  @Output()
  onValueCahnged = new EventEmitter<{
    body: Partial<RunningCreateDto>,
    isValid: boolean
  }>();

  targetType: TargetType = TargetType.Distance;

  body: Partial<RunningCreateDto> = {
    goalType: this.targetType
  };

  validation: {
    goalValue?: string;
  } = {};

  get TargetType() {
    return TargetType;
  }

  get targetOptions() {
    return this.targetTypeOptions.options;
  }
  private validateGoal(value: number | undefined) {

    if (value == null) {
      this.validation.goalValue = 'Обязательное поле';
    } else {
      const result = this.targetTypeOptions
        .options[this.targetType]
        .validation(value);

      this.validation.goalValue = result ?? undefined;
    }

    this.emitState();
  }

  private emitState() {
    const hasErrors = Object
      .values(this.validation)
      .some(v => v !== undefined);

    this.onValueCahnged.emit({
      body: this.body,
      isValid: !hasErrors
    });
  }

  onGoalChange(value: string) {

    const numeric = value === '' ? undefined : Number(value);

    const fieldName =
      (this.targetTypeOptions as any).options[this.targetType].fieldName

    this.body = {
      ...this.body,
      goalType: this.targetType,
      [fieldName]: numeric
    };

    this.validateGoal(numeric);
  }

  onDescriptionChange(value: string) {
    this.body.description = value;
    this.emitState();
  }

  onTargetTypeChange(type: TargetType) {
    this.targetType = type;
    this.body.goalType = type;

    delete this.body.targetDistanceKm;
    delete this.body.targetDurationMinutes;

    this.validation.goalValue = 'Обязательное поле';
    this.emitState();
  }
}