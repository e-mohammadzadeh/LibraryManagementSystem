using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Domain.Exceptions;

public class TranslatorNotFoundException(Guid id) : NotFoundException("Translator", id);