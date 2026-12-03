export enum ReservationStatus {
  Pending = 0,
  Approved = 1,
  Cancelled = 2
}

export const ReservationStatusLabel: Record<ReservationStatus, string> = {
  [ReservationStatus.Pending]: 'Bekliyor',
  [ReservationStatus.Approved]: 'Onaylandı',
  [ReservationStatus.Cancelled]: 'İptal Edildi'
}
