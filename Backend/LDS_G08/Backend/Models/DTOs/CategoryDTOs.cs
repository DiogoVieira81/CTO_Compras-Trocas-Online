using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs
{
    public class CategoryDTO
    {
        /// <summary>
        /// The unique identifier of the category.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the category.
        /// </summary>
        public string Name { get; set; } = null!;

        public bool Approved { get; set; }
        public bool IsDeleted { get; set; }
    }


}