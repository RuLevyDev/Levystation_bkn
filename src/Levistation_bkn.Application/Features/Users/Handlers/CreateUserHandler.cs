using System;
using MediatR;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;
using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Application.Interfaces;

namespace Levistation_bkn.Application.Features.Users.Handlers;

/// <summary>
/// Handler encargado de crear usuarios
/// dentro del sistema.
/// </summary>
public class CreateUserHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUserRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Inicializa una nueva instancia del handler de creaciÃ³n de usuarios.
    /// </summary>
    /// <param name="repository">
    /// Repositorio utilizado para consultar y persistir usuarios.
    /// </param>
    /// <param name="passwordHasher">
    /// Servicio utilizado para generar el hash seguro de la contraseÃ±a.
    /// </param>
    /// <param name="unitOfWork">
    /// Unidad de trabajo utilizada para persistir cambios de forma transaccional.
    /// </param>
    public CreateUserHandler(
        IUserRepository repository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Ejecuta el caso de uso de creaciÃ³n de usuarios.
    /// </summary>
    /// <param name="command">
    /// Comando que contiene los datos del usuario a crear.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Identificador del usuario creado.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Se produce cuando ya existe un usuario con el mismo correo electrÃ³nico.
    /// </exception>
    public async Task<Guid> Handle(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        var existingUser = await _repository.GetByEmailAsync(
            command.Email,
            cancellationToken);

        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                "A user with the same email already exists.");
        }

        var hash = _passwordHasher.Hash(command.Password);

        var user = new User(
            command.Name,
            command.Email,
            hash,
            command.Role);

        await _repository.AddAsync(user, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
