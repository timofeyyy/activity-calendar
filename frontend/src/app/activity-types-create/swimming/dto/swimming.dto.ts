import { TargetType } from "../../../../enum/app.enum"
import { CreateDtoBase } from "../../dto/create.dto";

export interface SwimmingCreateDto extends CreateDtoBase {
    goalType: TargetType,
    targetDistanceKm: number,
    targetDurationMinutes: number,
}