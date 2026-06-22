using ITI.Business.DTOs.Topics;
namespace ITI.Business.Interfaces;
public interface ITopicService { Task<List<TopicReadDto>> GetAll(); Task<TopicReadDto?> GetById(int id); Task<TopicReadDto> Add(TopicCreateDto dto); Task<bool> Update(int id,TopicUpdateDto dto); Task<bool> Delete(int id); }
