import { TargetType } from "../../../enum/app.enum"

export interface ActivityDto {
    type: string,
    discription: string,
    progress: number
}

export interface ActivityTypeDto {
    id: number, 
    alias: string,
    name: string
}

export interface ActivityResponse {
    id: number, 
    activityType: number,
    date: string, 
    goalType: TargetType,
    targetDistanceKm?: number,
    targetDurationMinutes?: number,
    targetRepetitions?: number,
    actualDistanceKm?: number,
    actualDurationMinutes?: number
    actualRepetitions?: number,
    exerciseName?: string,
    description?: string
}