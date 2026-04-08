using AutoMapper;
using ContactSystem.Application.Dtos;
using ContactSystem.Application.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactSystem.Application.Mapping
{
    public class ContactMappingProfile : Profile
    {
        public ContactMappingProfile()
        {
            CreateMap<ContactEntity, ContactDto>()
                .ForMember(
                    destination => destination.FullName,
                    options => options.MapFrom(src => $"{src.FirstName} {src.LastName}"));
        }
    }
}
