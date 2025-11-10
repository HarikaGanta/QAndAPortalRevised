using AutoMapper;
using QAndAPortal.DAL.Entities.User;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        //everything in userdto shld be mapped to user
        CreateMap<CreateUserDto, User>();
        CreateMap<User, UserDto>();
        CreateMap<UpdateUserDto, User>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<CreateQuestionDto, Question>();
        CreateMap<Question, QuestionDto>();
        CreateMap<UpdateQuestionDto, Question>()
                    .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<CreateAnswerDto, Answer>();
        CreateMap<Answer, AnswerDto>();
        CreateMap<UpdateAnswerDto, Answer>()
                    .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        
        
    }
}