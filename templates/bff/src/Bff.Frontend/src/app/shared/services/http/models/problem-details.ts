import {Problem} from './problem';

export interface ProblemDetails {
  detail: string;
  instance: string;
  title: string;
  type: string;
  statusCode: number;
  errors?: Problem[]
}
