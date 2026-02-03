using AutoMapper;
using MediatR;
using ParkingManagement.Application.Common.Models;
using ParkingManagement.Domain.Entities;
using ParkingManagement.Domain.Interfaces;

namespace ParkingManagement.Application.Features.Reservations.Commands.CreateReservation;

public class CreateReservationCommandHandler
    : IRequestHandler<CreateReservationCommand, ReservationDto>
{
    // les propriétés privées en lecture seule pour les dépendances
    private readonly IReservationRepository _reservationRepository;
    private readonly IParkingSlotRepository _parkingSlotRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IQrCodeService _qrCodeService;
    private readonly IEmailService _emailService;
    private readonly IPaymentService _paymentService;
    private readonly IMapper _mapper;

    //le constructuer pour l'injection de dépendance
    public CreateReservationCommandHandler(
        IReservationRepository reservationRepository,
        IParkingSlotRepository parkingSlotRepository,
        IClientRepository clientRepository,
        IQrCodeService qrCodeService,
        IEmailService emailService,
        IPaymentService paymentService,
        IMapper mapper)
    {
        _reservationRepository = reservationRepository;
        _parkingSlotRepository = parkingSlotRepository;
        _clientRepository = clientRepository;
        _qrCodeService = qrCodeService;
        _emailService = emailService;
        _paymentService = paymentService;
        _mapper = mapper;
    }

    public async Task<ReservationDto> Handle(
        CreateReservationCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Vérifier la place
            var place = await _parkingSlotRepository.GetByIdAsync(request.ParkingSlotId);
            if (place == null || !place.EstDisponible())
                throw new Exception("Place non disponible");

            // 2. Vérifier le client
            var client = await _clientRepository.GetByEmailAsync(request.ClientEmail);
            if (client == null)
                throw new Exception("Client non trouvé");

            // 3. Valider les dates
            if (request.DateDebut >= request.DateFin)
                throw new Exception("Dates invalides");

            // 4. Créer la réservation
            var reservation = new Reservation(
                request.ParkingSlotId,
                client.Id,
                request.DateDebut,
                request.DateFin,
                request.ImmatriculationVehicule);

            // 5. Générer QR Code
            var qrCode = await _qrCodeService.GenerateQrCodeAsync(reservation.NumeroReservation);

            // 6. Traiter le paiement
            var montant = reservation.CalculerMontant();
            var paiementReussi = await _paymentService.ProcessPaymentAsync(montant, "CARTE");

            if (!paiementReussi)
                throw new Exception("Paiement échoué");

            // 7. Confirmer la réservation
            reservation.ConfirmerPaiement(qrCode);
            place.Reserver();

            // 8. Sauvegarder
            await _reservationRepository.AddAsync(reservation);
            await _parkingSlotRepository.UpdateAsync(place);
            await _reservationRepository.SaveAsync();

            // 9. Envoyer email (optionnel)
            //try
            //{
            //    await _emailService.SendReservationConfirmationAsync(
            //        client.Email,
            //        reservation.NumeroReservation,
            //        reservation.DateDebut,
            //        reservation.DateFin);
            //}
            //catch { /* Ignorer les erreurs d'email */ }

            // 10. Retourner le DTO
            return _mapper.Map<ReservationDto>(reservation);
        }
        catch (Exception ex)
        {
            // Log l'erreur pour le débogage
            Console.WriteLine($"❌ Erreur création réservation: {ex.Message}");
            throw; // Relancer l'exception pour le middleware
        }
    }
}