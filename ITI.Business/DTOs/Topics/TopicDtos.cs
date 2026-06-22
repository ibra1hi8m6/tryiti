using System.ComponentModel.DataAnnotations;
namespace ITI.Business.DTOs.Topics;
public record TopicReadDto(int Id,string Name);
public class TopicCreateDto { [Required,MaxLength(50)] public string Name { get; set; }=""; }
public class TopicUpdateDto : TopicCreateDto { }
