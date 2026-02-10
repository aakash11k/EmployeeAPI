using AutoMapper;
using EmployeeAPI.Models;
using EmployeeAPI.DTOs;
namespace EmployeeAPI.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDTO>().ReverseMap();
        }
    }
}