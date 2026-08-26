using Microsoft.EntityFrameworkCore;
using pitch_vn_be_dotnet.Models;
using System.Linq;
using pitch_vn_be_dotnet.Models.MasterData;

namespace pitch_vn_be_dotnet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<PlayerProfile> PlayerProfiles { get; set; }
        public DbSet<Pitche> Pitches { get; set; }
        public DbSet<SubPitche> SubPitches { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }
        public DbSet<PitchBooking> PitchBookings { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<Challenge> Challenges { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<PostInteraction> PostInteractions { get; set; }
        public DbSet<PostLike> PostLikes { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<Tournament> Tournaments { get; set; }
        public DbSet<TournamentTeam> TournamentTeams { get; set; }
        public DbSet<TournamentMatche> TournamentMatches { get; set; }

        // Master Data DbSets
        public DbSet<PositionGroup> PositionGroups { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Foot> Foots { get; set; }
        public DbSet<Rank> Ranks { get; set; }
        public DbSet<PitchType> PitchTypes { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<ChallengeType> ChallengeTypes { get; set; }
        public DbSet<ChallengeIndividualSubtype> ChallengeIndividualSubtypes { get; set; }
        public DbSet<ChallengeFormat> ChallengeFormats { get; set; }
        public DbSet<ChallengeFeeSplit> ChallengeFeeSplits { get; set; }
        public DbSet<PostType> PostTypes { get; set; }
        public DbSet<TournamentFormat> TournamentFormats { get; set; }

        // Junction DbSets
        public DbSet<PlayerPosition> PlayerPositions { get; set; }
        public DbSet<ChallengeTargetRank> ChallengeTargetRanks { get; set; }
        public DbSet<ChallengeNeededPosition> ChallengeNeededPositions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<PlayerProfile>()
                .Property(p => p.SocialLinks)
                .HasColumnType("jsonb");

            modelBuilder.Entity<TournamentTeam>()
                .HasKey(t => new { t.TournamentId, t.TeamId });
                
            modelBuilder.Entity<PlayerPosition>()
                .HasKey(p => new { p.PlayerProfileId, p.PositionId });
                
            modelBuilder.Entity<ChallengeTargetRank>()
                .HasKey(c => new { c.ChallengeId, c.RankId });
                
            modelBuilder.Entity<ChallengeNeededPosition>()
                .HasKey(c => new { c.ChallengeId, c.PositionId });

            modelBuilder.Entity<PostLike>()
                .HasIndex(pl => new { pl.PostId, pl.UserId })
                .IsUnique();
        }
    }
}
// Trigger restart
