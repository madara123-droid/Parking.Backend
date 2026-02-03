using AutoMapper;
using MediatR;
using MediatR;
using ParkingManagement.Application.Common.Models;
using ParkingManagement.Application.Common.Models;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Interfaces;
using ParkingManagement.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingManagement.Application.Features.Authentication.Commands.Register;

public class RegisterCommandHandler
    : IRequestHandler<RegisterCommand, UtilisateurDto>
{
    private readonly IUtilisateurRepository _utilisateurRepository;
    private readonly IMapper _mapper;

    public RegisterCommandHandler(
        IUtilisateurRepository utilisateurRepository,
        IMapper mapper)
    {
        _utilisateurRepository = utilisateurRepository;
        _mapper = mapper;
    }

    public async Task<UtilisateurDto> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Vérifier si l'email existe déjà
        if (await _utilisateurRepository.EmailExisteAsync(request.Email))
            throw new Exception("Un utilisateur avec cet email existe déjà");

        // 2. Hasher le mot de passe (simplifié pour l'exemple)
        var motDePasseHash = HashPassword(request.MotDePasse);

        // 3. Créer l'utilisateur selon le rôle
        Utilisateur utilisateur = request.Role.ToUpper() switch
        {
            "CLIENT" => new Client(request.Nom, request.Email, request.Telephone,
                request.Immatriculation ?? "", motDePasseHash),
            "AGENT" => new Agent(request.Nom, request.Email, request.Telephone,
                request.Matricule ?? "", motDePasseHash),
            "ADMIN" => new Admin(request.Nom, request.Email, request.Telephone, motDePasseHash),
            _ => throw new Exception("Rôle invalide")
        };

        // 4. Sauvegarder
        await _utilisateurRepository.AddAsync(utilisateur);
        await _utilisateurRepository.SaveAsync();

        return _mapper.Map<UtilisateurDto>(utilisateur);
    }

    private string HashPassword(string password)
    {
        // En production, utiliser BCrypt ou similar
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }
}