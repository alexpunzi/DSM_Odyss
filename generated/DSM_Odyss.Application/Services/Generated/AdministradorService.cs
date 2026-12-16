using DSM_Odyss.Application.Abstractions;
using DSM_Odyss.Application.Exceptions;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Domain.Enums;

namespace DSM_Odyss.Application.Services;

public sealed partial class AdministradorService : ServiceEntity<Administrador>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAdministradorRepository _repository;
    private readonly IHariaPasswordHasher _passwordHasher;
    private readonly IHariaTokenGenerator _tokenGenerator;

    public AdministradorService(IUnitOfWork unitOfWork)
        : this(unitOfWork, ownsUnitOfWork: false)
    {
    }

    public AdministradorService(IUnitOfWorkFactory unitOfWorkFactory)
        : this(unitOfWorkFactory.Create(), ownsUnitOfWork: true)
    {
    }

    private AdministradorService(IUnitOfWork unitOfWork, bool ownsUnitOfWork) : base(unitOfWork, unitOfWork.AdministradorRepository, ownsUnitOfWork)
    {
        _unitOfWork = unitOfWork;
        _repository = unitOfWork.AdministradorRepository;
        _passwordHasher = unitOfWork.PasswordHasher;
        _tokenGenerator = unitOfWork.TokenGenerator;
    }

    public Task<Administrador> AddAdministradorDefaultAsync(Administrador entity)
    {
        HashPasswordProperties(entity);
        return AddDefaultAsync(entity);
    }

    public Task DeleteAdministradorDefaultAsync(int id) =>
        DeleteDefaultAsync(id);

    public Task<Administrador?> ReadOIDAdministradorDefaultAsync(int id) =>
        ReadOIDDefaultAsync(id);

    public Task<IReadOnlyList<Administrador>> ReadAllAdministradorDefaultAsync() =>
        ReadAllDefaultAsync();

    public Task<Administrador> ModifierAdministradorDefaultAsync(Administrador entity)
    {
        HashPasswordProperties(entity);
        return ModifierDefaultAsync(entity);
    }

    private void HashPasswordProperties(Administrador entity)
    {
        if (entity.Password is not null)
        {
            entity.Password = _passwordHasher.HashPasswordIfNeeded(entity.Password);
        }
    }

    public async Task<Administrador> CrearAdministradorAsync(string p_user, string p_password, string p_nombre, string p_email)
    {
        Administrador entity = new Administrador
        {
            User = p_user,
            Password = _passwordHasher.HashPasswordIfNeeded(p_password),
            Nombre = p_nombre,
            Email = p_email,
        };

        await _repository.SaveAsync(entity);
        return entity;
    }

    public async Task BorrarAdministradorAsync(int p_oid)
    {
        Administrador entity = await _repository.ReadAsync(p_oid)
            ?? throw new ModelException("Administrador not found.");
        await _repository.DeleteAsync(entity);
    }

    public async Task ModificarAdministradorAsync(int p_oid, string p_user, string p_password, string p_nombre, string p_email)
    {
        Administrador entity = await _repository.ReadAsync(p_oid)
            ?? throw new ModelException("Administrador not found.");
        entity.User = p_user;
        entity.Password = _passwordHasher.HashPasswordIfNeeded(p_password);
        entity.Nombre = p_nombre;
        entity.Email = p_email;
        await _repository.SaveAsync(entity);
    }

    public async Task<Administrador?> LeerAdministradorOIDAsync(int p_oid)
    {
        return await _repository.ReadAsync(p_oid);
    }

    public async Task<IReadOnlyList<Administrador>> LeerTodosAdministradoresAsync()
    {
        return await _repository.ReadAllAsync();
    }

    public async Task<string?> LoginAsync(int p_oid, string p_password)
    {
        try
        {
            Administrador? entity = await _repository.ReadAsync(p_oid);
            if (entity is null)
            {
                return null;
            }

            if (!_passwordHasher.VerifyPassword(entity.Password, p_password))
            {
                return null;
            }

            var tokenSubject = Convert.ToString(entity.Id, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
            var tokenClaims = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["id"] = Convert.ToString(entity.Id, System.Globalization.CultureInfo.InvariantCulture),
            };
            return _tokenGenerator.CreateToken(tokenSubject, tokenClaims);
        }
        catch (Exception)
        {
            return null;
        }
    }
}
