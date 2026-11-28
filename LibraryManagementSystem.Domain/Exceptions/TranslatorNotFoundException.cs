namespace LibraryManagementSystem.Domain.Exceptions;

public class TranslatorNotFoundException : NotFoundException
{
	public TranslatorNotFoundException(Guid translatorId) : base("Translator", translatorId) { }
}