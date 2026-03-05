import { Injectable } from "@angular/core";
import { TargetType } from "../enum/app.enum";

@Injectable()
export class TargetTypeOprionsService {
    #options: any = {
        [`${TargetType.Distance}`]: {
            unit: "км",
            alias: "Расстояние",
            fieldName: "targetDistanceKm",
            validation: (value: number) => {
                if (value > 0 && value <= 100) {
                    return null
                }
                return "Дистанция минимум 0-100 км"
            }
        },
        [`${TargetType.Duration}`]: {
            unit: "мин",
            alias: "Продолжительность",
            fieldName: "targetDurationMinutes",
            validation: (value: number) => {
                if (value > 0 && value <= 60 * 24) {
                    return null
                }
                return `Продолжительность минимум 60*24 = ${60 * 24} минут, больше не успеешь :)`
            }
        },
        [`${TargetType.Repetition}`]: {
            unit: "кол-во",
            alias: "Повторения",
            fieldName: "targetRepetitions",
            validation: (value: number) => {

                return null
            }
        },
    }

    get options() {
        return this.#options
    }

    override(targetType: TargetType, key: string, value: any) {
        this.#options[targetType][key] = value
    }
}