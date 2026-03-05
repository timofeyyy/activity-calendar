import { NgClass, DatePipe } from "@angular/common"
import { Component, EventEmitter, Input, OnChanges, OnInit, Output } from "@angular/core"
import { FormsModule } from "@angular/forms"
import { CommunicationService } from "../../services/component.communication"
import { CalendarActions } from "../../enum/app.enum"

@Component({
  selector: 'app-calendar-pick',
  imports: [NgClass, FormsModule, DatePipe],
  providers: [DatePipe],
  templateUrl: './calendar-pick.html',
  styleUrls: ['../../styles.css', './calendar-pick.css'],
})
export class CalendarPick implements OnInit  {

  constructor(
    private readonly datePipe: DatePipe,
    private readonly communication: CommunicationService
  ) {}

  pickedDate: Date | undefined
  @Output()
  dashboardOpen: EventEmitter<Date> = new EventEmitter()
  
  get PickedDate() {
    return this.pickedDate
  }

  

  ngOnInit(): void {
    const from = new Date(2026, 0, 1)
    const to = new Date(2027, 11, 31)
    if (this.pickedDate) {
      this.currentDate = this.pickedDate.getDate()
      this.currentMonth = this.pickedDate.getMonth()
      this.currentFullYear = this.pickedDate.getFullYear()
    }
    else {
      this.currentDate = to.getDate()
      this.currentMonth = to.getMonth()
      this.currentFullYear = to.getFullYear()
    }

    this.toMonth = to.getMonth()
    this.toDate = to.getDate()
    this.toFullYear = to.getFullYear()
    this.fromMonth = from.getMonth()
    this.fromFullYear = from.getFullYear()
    for (let i = this.fromFullYear; i <= this.toFullYear; i++) {
      this.years.push(i)
    }
    this.currentMonthes = Array.from(this.monthes).slice(0, this.toMonth + 1)
    this.getCells()
    console.log(this.currentDate,
      this.currentMonth,
      this.currentFullYear, this.PickedDate?.getDate(), this.PickedDate?.getMonth(), this.PickedDate?.getFullYear())
  }

  currentMonthes: string[] = []
  monthes: string[] = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
  monthStr!: string

  diplayedCells: {
    date: number,
    active: boolean
  }[] = []

  fromMonth!: number
  fromFullYear!: number
  toDate!: number
  toMonth!: number
  toFullYear!: number
  currentDate!: number
  currentMonth!: number
  currentFullYear!: number
  years: number[] = []
  selectedCell!: boolean
  pickDate(date: number) {
    this.currentDate = date
    const newDate = new Date(this.currentFullYear, this.currentMonth, this.currentDate)
    if(this.currentFullYear == this.pickedDate?.getFullYear() && this.currentMonth == this.pickedDate.getMonth() && this.pickedDate.getDate() == this.currentDate) {
      this.pickedDate = undefined
    }
    else {
      this.pickedDate = newDate
    }
    console.log(this.pickedDate)
    this.dashboardOpen.emit(this.PickedDate)
    this.communication.send(CalendarActions.SELECT_DATE, { pickedDate: this.pickedDate })
  }
  pickMonth(event: any) {
    const name = event.target.value
    this.currentMonth = this.monthes.findIndex((month) => name === month)
    this.getCells()
  }

  pickFullYear(event: any) {
    const year = Number(event.target.value)
    if (year == this.toFullYear) {
      this.currentMonth = this.toMonth
    }
    this.currentFullYear = year
    this.getCells()
  }

  prev() {
    if (this.fromMonth >= this.currentMonth && this.fromFullYear >= this.currentFullYear) {
      return
    }
    this.currentMonth--
    if (this.currentMonth === -1) {
      this.currentMonth = 11
      this.currentFullYear--
    }
    this.getCells()
  }

  next() {
    if (this.toMonth <= this.currentMonth && this.toFullYear <= this.currentFullYear) {
      return
    }
    this.currentMonth++
    if (this.currentMonth === 12) {
      this.currentMonth = 0
      this.currentFullYear++
    }
    this.getCells()
  }

  getCells() {
    this.diplayedCells = []
    const firstCurrent = new Date(this.currentFullYear, this.currentMonth, 1)
    const lastCurrent = new Date(this.currentFullYear, this.currentMonth + 1, 0)
    const lastPrev = new Date(this.currentFullYear, this.currentMonth, 0)
    const firstCurrentDay = firstCurrent.getDay() == 0 ? 7 : firstCurrent.getDay()
    let firstCurrentDate = firstCurrent.getDate()
    const lastCurrentDate = lastCurrent.getDate()
    let start = lastPrev.getDate() - firstCurrentDay + 2

    for (let i = 0, k = 1; i < 5; i++) {
      for (let j = 0; j < 7; j++) {
        if (i == 0 && j < firstCurrentDay - 1) {
          this.diplayedCells.push({
            active: false,
            date: start
          })
          start++
        }
        else if (firstCurrentDate <= lastCurrentDate) {
          this.diplayedCells.push({
            active: !(this.toFullYear == this.currentFullYear && this.toMonth == this.currentMonth && this.toDate <= firstCurrentDate),
            date: firstCurrentDate
          })
          firstCurrentDate++
        }
        else {
          this.diplayedCells.push({
            active: false,
            date: k
          })
          k++
        }
      }
    }
    this.currentMonthes = Array.from(this.monthes).slice(0, this.toFullYear == this.currentFullYear ? this.toMonth + 1 : 12)

    this.monthStr = this.currentMonthes[this.currentMonth]
  }



  formatSpecificDate(date: Date): string | null {
    return this.datePipe.transform(date, 'yyyy.MM.dd');
  }
}
