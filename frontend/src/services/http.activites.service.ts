import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { ActivityResponse, ActivityTypeDto } from "../app/side-dashboard/dto/activity.dto";
import { ActivityType } from "../enum/app.enum";

@Injectable()
export class HttpActivitesService {
    constructor(
        private readonly httpClient: HttpClient
    ) { }

    getTypes() {
        return this.httpClient.get<ActivityTypeDto[]>("http://localhost:5000/api/UserActivities/activity-types")
    }



    postActivity(activityName: string, body: any) {
        console.log(body)
        return this.httpClient.post<ActivityResponse>(`http://localhost:5000/api/${activityName.toLowerCase()}`, body)
    }
    deleteActivity(activityName: string, activityId: number) {
        return this.httpClient.delete<any>(`http://localhost:5000/api/${activityName.toLowerCase()}/${activityId}`)
    }

    updateActivity(activityName: string, activityId: number, update: Partial<ActivityResponse>) {
        return this.httpClient.put<any>(`http://localhost:5000/api/${activityName.toLowerCase()}/${activityId}`, update)
    }

    getUserActivitesByDate(date: string) {
        return this.httpClient.get<ActivityResponse[]>(`http://localhost:5000/api/useractivities/1/${date}`)
    }
    getUserActivites() {
        return this.httpClient.get<ActivityResponse[]>(`http://localhost:5000/api/useractivities/1/`)
    }
}