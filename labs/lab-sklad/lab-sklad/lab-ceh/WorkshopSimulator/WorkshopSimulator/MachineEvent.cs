// Запись журнала: неизменяемый факт о событии со станком.
public record MachineEvent(int Day, string MachineName, string Description);
