namespace CustomerDeduplication.Models;

public record Customer(
	int CustomerId,
	string Name,
	string Email,
	string Phone,
	int Age,
	string[] Interests
);
