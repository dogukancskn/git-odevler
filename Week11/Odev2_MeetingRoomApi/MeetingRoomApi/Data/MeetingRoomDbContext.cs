using System;
using MeetingRoomApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomApi.Data;

public class MeetingRoomDbContext(DbContextOptions<MeetingRoomDbContext> options)
    : DbContext(options)
{
    public DbSet<Booking> Bookings => Set<Booking>();
}
