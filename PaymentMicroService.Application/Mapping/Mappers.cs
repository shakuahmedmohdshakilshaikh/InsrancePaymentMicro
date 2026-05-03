using AutoMapper;
using PaymentMicroService.Application.DTO;
using PaymentMicroService.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Application.Mapping
{
    public class Mappers : Profile
    {
        public Mappers()
        {
            CreateMap<Payment, PaymentResponseDTO>();
        }
    }
}
