import { TargetType } from "../../../../enum/app.enum"
import { CreateDtoBase } from "../../dto/create.dto";

export interface YogaCreateDto extends CreateDtoBase {
    targetDurationMinutes: number,
    exerciseName: string
}