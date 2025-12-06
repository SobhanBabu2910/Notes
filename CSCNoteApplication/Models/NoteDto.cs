using CSCNoteAppDomain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSCNotesApplication.Models
{
    public class NoteDto
    {
        public int Id { get; set; }
        public string Title { get; set; } 
        public string Content { get; set; }
        public Priority? Priority { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
