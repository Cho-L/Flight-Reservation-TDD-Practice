using Domain;
using FluentAssertions;

namespace FlightTest
{
    public class UnitTest1
    {
        [Fact]
        public void Booking_reduces_the_number_of_seats()
        {
            var flight = new Flight(seatCapacity : 3);
            flight.Book("whro152@naver.com", 1);
            flight.RemainingNumberOfSeats.Should().Be(2);
        }

        [Fact]
        public void Avoids_overbooking()
        {
            // Given
            var flight = new Flight(seatCapacity : 3);

            // When
            var error = flight.Book("whro152@naver.com", 4); 

            // Then
            error.Should().BeOfType<OverbookingError>();

        }

        [Fact]
        public void Books_flights_successfully()
        {
            // Given
            var flight = new Flight(seatCapacity : 3);
            // When
            var error = flight.Book("whro152@naver.com", 1);

            // Then
            error.Should().BeNull();
        }
    }
}
