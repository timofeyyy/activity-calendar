import { Component, EventEmitter, Output } from '@angular/core';
import { YogaCreateDto } from './dto/yoga.dto';
import { TargetTypeOprionsService } from '../../../services/target.type.options.service';
import { TargetType } from '../../../enum/app.enum';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-yoga',
  imports: [FormsModule],
  templateUrl: './yoga.html',
  styleUrl: '../creation-form.scss',
})
export class Yoga {

  constructor(
    private readonly targetTypeOptions: TargetTypeOprionsService
  ) {}

  @Output()
  onValueCahnged = new EventEmitter<{
    body: Partial<YogaCreateDto>,
    isValid: boolean
  }>();

  body: Partial<YogaCreateDto> = {};

  validation: {
    exerciseName?: string;
    targetDurationMinutes?: string;
  } = {};

  targetType: TargetType = TargetType.Duration;

  get TargetType() {
    return TargetType;
  }

  get targetOptions() {
    return this.targetTypeOptions.options;
  }

  /* =======================================================
     ВАЛИДАЦИЯ
  ======================================================= */

  private validateField(field: keyof typeof this.validation) {

    switch (field) {

      case 'exerciseName':
        if (!this.body.exerciseName || this.body.exerciseName.trim() === '') {
          this.validation.exerciseName = 'Обязательное поле';
        } else {
          this.validation.exerciseName = undefined;
        }
        break;

      case 'targetDurationMinutes':
        if (this.body.targetDurationMinutes == null) {
          this.validation.targetDurationMinutes = 'Обязательное поле';
        } else {
          const result = this.targetTypeOptions
            .options[this.targetType]
            .validation(this.body.targetDurationMinutes);

          this.validation.targetDurationMinutes = result ?? undefined;
        }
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

  /* =======================================================
     ОБРАБОТЧИКИ
  ======================================================= */

  onExerciseNameChange(value: string) {
    this.body.exerciseName = value;
    this.validateField('exerciseName');
  }

  onDurationChange(value: string) {
    this.body.targetDurationMinutes =
      value === '' ? undefined : Number(value);

    this.validateField('targetDurationMinutes');
  }

  onDescriptionChange(value: string) {
    this.body.description = value;
    this.emitState();
  }
}