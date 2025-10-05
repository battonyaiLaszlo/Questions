using AutoMapper;
using Question.Shared.DTOs;
using Questions.DataAccess.Models;

namespace Questions.WebAPI.Infrastructure
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //CreateMap<RegisterRequestDto, User>(MemberList.Source);

            //CreateMap<User, LoginRequestDto>(MemberList.Destination);

            CreateMap<DataAccess.Models.Question, QuestionResponseDto>(MemberList.Destination);
            CreateMap<Answer, AnswerResponseDto>(MemberList.Destination);
        }
    }
}