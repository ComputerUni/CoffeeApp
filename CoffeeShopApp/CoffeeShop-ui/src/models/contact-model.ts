export interface ContactModel{
  id: number,
  name: string,
  email: string,
  subject: string,
  message: string,
  adminReply?: string;
  isReplied: boolean;
  repliedAt?: Date;
  createdDate: Date
}
