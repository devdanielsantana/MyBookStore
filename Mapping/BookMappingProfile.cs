using AutoMapper;
using MyBookStore.Communication.Requests;
using MyBookStore.Models;

namespace MyBookStore.Mapping
{
    public class BookMappingProfile : Profile
    {
        public BookMappingProfile()
        {
            CreateMap<RequestRegisterBookJson, Book>();
        }
    }
}
