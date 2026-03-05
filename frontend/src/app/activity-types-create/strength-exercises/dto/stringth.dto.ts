import { TargetType } from "../../../../enum/app.enum"
import { CreateDtoBase } from "../../dto/create.dto";

export interface StrengthCreateDto extends CreateDtoBase {
    targetRepetitions: number,
    exerciseName: string
}