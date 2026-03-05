import { Component, EventEmitter, Output } from '@angular/core';
import { TargetTypeOprionsService } from '../../../services/target.type.options.service';
import { StrengthCreateDto } from './dto/stringth.dto';
import { TargetType } from '../../../enum/app.enum';

@Component({
  selector: 'app-strength-exercises',
  templateUrl: './strength-exercises.html',
  styleUrl: '../creation-form.scss',
})
export class StrengthExercises {

  constructor(
    private readonly targetTypeOptions: TargetTypeOprionsService
  ) {}

  @Output()
  onValueCahnged = new EventEmitter<{
    body: Partial<StrengthCreateDto>,
    isValid: boolean
  }>();

  body: Partial<StrengthCreateDto> = {};

  targetType: TargetType = TargetType.Duration;

  get TargetType() {
    return TargetType;
  }

  get targetOptions() {
    return this.targetTypeOptions.options;
  }

  validation: {
    exerciseName?: string;
    targetRepetitions?: string;
    description?: string;
  } = {};

  private validateField(field: keyof typeof this.validation) {

    switch (field) {

      case 'exerciseName':
        if (!this.body.exerciseName || this.body.exerciseName.trim() === '') {
          this.validation.exerciseName = 'Обязательное поле';
        } else {
          this.validation.exerciseName = undefined;
        }
        break;

      case 'targetRepetitions':
        if (this.body.targetRepetitions == null) {
          this.validation.targetRepetitions = 'Обязательное поле';
        } else {
          const result = this.targetTypeOptions
            .options[this.targetType]
            .validation(this.body.targetRepetitions);

          this.validation.targetRepetitions = result ?? undefined;
        }
        break;

      case 'description':
        this.validation.description = undefined;
        break;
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

  onDurationChange(value: string) {
    this.body.targetRepetitions =
      value === '' ? undefined : Number(value);

    this.validateField('targetRepetitions');
  }

  onExerciseNameChange(value: string) {
    this.body.exerciseName = value;
    this.validateField('exerciseName');
  }

 onDescriptionChnage(value: string) {
  this.body.description = value;
  this.validateField('description');
}
}