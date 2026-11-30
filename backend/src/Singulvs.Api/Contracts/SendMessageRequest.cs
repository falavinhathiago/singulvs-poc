using System.ComponentModel.DataAnnotations;
using Singulvs.Domain.Conversations;

namespace Singulvs.Api.Contracts;

public sealed record SendMessageRequest(
    [Required, MaxLength(MessageText.MaxLength)] string Text,
    InputMode InputMode = InputMode.Text);
