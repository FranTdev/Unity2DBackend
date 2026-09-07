namespace Unity2D.Application.DTOs;

public class PlayerMovementDto
{
    public string PlayerId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public string Direction { get; set; } = string.Empty;
    public int AvatarIndex { get; set; } = 0;
}

// Alias para compatibilidad
public class PlayerMovementDTO : PlayerMovementDto { }