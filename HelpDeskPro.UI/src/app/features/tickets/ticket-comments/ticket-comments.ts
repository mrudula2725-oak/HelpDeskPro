
import { CommonModule } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  Input,
  OnInit
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Api } from '../../../core/services/api';

interface TicketComment {
  id?: number;
  ticketId?: number;
  userId?: number;
  commentText?: string;
  comment?: string;
  content?: string;
  createdAt?: string;
}

interface TicketCommentsResponse {
  ticketId: number;
  totalComments: number;
  comments: TicketComment[];
}

interface AddCommentResponse {
  message: string;
  comment: TicketComment;
}

@Component({
  selector: 'app-ticket-comments',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './ticket-comments.html',
  styleUrl: './ticket-comments.css'
})
export class TicketComments implements OnInit {
  @Input() ticketId = 0;

  comments: TicketComment[] = [];
  totalComments = 0;

  loading = false;
  submitting = false;

  errorMessage = '';
  successMessage = '';
  newComment = '';

  constructor(
    private api: Api,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    if (this.ticketId > 0) {
      this.loadComments();
    }
  }

  loadComments(): void {
    if (this.ticketId <= 0) {
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.api.get<TicketCommentsResponse>(
      `tickets/${this.ticketId}/comments`
    ).subscribe({
      next: (response) => {
        this.comments = response.comments ?? [];
        this.totalComments = response.totalComments ?? 0;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Comments API error:', error);

        this.errorMessage =
          'Unable to load comments. Please try again.';

        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  addComment(): void {
    const commentText = this.newComment.trim();

    if (!commentText) {
      this.errorMessage = 'Please enter a comment.';
      return;
    }

    if (commentText.length > 2000) {
      this.errorMessage =
        'Comment cannot exceed 2000 characters.';
      return;
    }

    if (this.ticketId <= 0) {
      this.errorMessage = 'Invalid ticket ID.';
      return;
    }

    this.submitting = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.api.post<AddCommentResponse>(
      `tickets/${this.ticketId}/comments`,
      { commentText }
    ).subscribe({
      next: (response) => {
        this.successMessage =
          response.message || 'Comment added successfully.';

        this.newComment = '';
        this.submitting = false;

        this.loadComments();
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Add comment API error:', error);

        this.errorMessage =
          error?.error?.message ||
          'Unable to add comment. Please try again.';

        this.submitting = false;
        this.cdr.detectChanges();
      }
    });
  }

  getCommentText(comment: TicketComment): string {
    return comment.commentText ??
      comment.comment ??
      comment.content ??
      '';
  }
}
