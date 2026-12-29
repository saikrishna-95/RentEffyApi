using System;
using System.Collections.Generic;
using System.Text;

namespace Renteffy.Domain.DTOs.UserTrans.Response
{
    public class DeleteAccountResponseDto
    {
        public bool Success { get; set; }
        public bool IsDeleted { get; set; }
        public string Message { get; set; } = string.Empty;
        public int PendingBookings { get; set; }
        public int PendingPayments { get; set; }
        public int PendingRefunds { get; set; }
        public int ActiveStays { get; set; }
        public int ActivePosts { get; set; }
    }
}
