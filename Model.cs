using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;

namespace Memoz
{
    // ユーザーテーブル
    [Table("user")]
    [Index(nameof(Username), IsUnique = true)] // {unique} 制約
    public class User
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("username")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [Column("passwd-hash")]
        public string PasswdHash { get; set; } = string.Empty;

        // ナビゲーションプロパティ（1人のユーザーは複数のメモを持つ）
        public List<Memo> Memos { get; set; } = new List<Memo>();
    }

    // メモテーブル
    [Table("memo")]
    public class Memo
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("created-time")]
        public DateTime CreatedTime { get; set; }

        [Column("updated-time")]
        public DateTime UpdatedTime { get; set; }

        [Column("content")]
        public string Content { get; set; } = string.Empty;

        [Column("userid")]
        public int UserId { get; set; }

        [Column("revision")]
        public int Revision { get; set; } = 0;

        [Column("delf")]
        public bool Delf { get; set; }

        // 外部キー設定（userid -> user.id）
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;

        // ナビゲーションプロパティ（1つのメモは複数の添付ファイルを持つ）
        public List<Attach> Attaches { get; set; } = new List<Attach>();
    }

    // 添付ファイルテーブル
    [Table("attach")]
    public class Attach
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("memoid")]
        public int MemoId { get; set; }

        [Column("identify")]
        public int Identify { get; set; }

        [Column("type")]
        public int Type { get; set; }

        [Required]
        [Column("path")]
        public string Path { get; set; } = string.Empty;

        // 外部キー設定（memoid -> memo.id）
        [ForeignKey(nameof(MemoId))]
        public Memo Memo { get; set; } = null!;

        public Attach(int id, int meoid, int identify, int type, String path)
        {
            this.Id = id;
            this.MemoId = meoid;
            this.Identify = identify;
            this.Type = type;
            this.Path = path;
        }
    }

    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Memo> Memos { get; set; }
        public DbSet<Attach> Attaches { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // SQLiteはサーバー名やパスワード不要で、DBファイルのパスを指定する
            var connStr = "Data Source=memo_app.db";
            optionsBuilder.UseSqlite(connStr);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 論理削除（delf == true）のメモを通常のSELECTで自動除外するグローバルフィルタ
            modelBuilder.Entity<Memo>()
                .HasQueryFilter(m => !m.Delf);

            // User -> Memo の削除挙動（ユーザー削除時にメモが残っている場合はエラーにする）
            modelBuilder.Entity<Memo>()
                .HasOne(m => m.User)
                .WithMany(u => u.Memos)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Memo -> Attach の削除挙動（メモを物理削除したら添付レコードも連鎖削除する）
            modelBuilder.Entity<Attach>()
                .HasOne(a => a.Memo)
                .WithMany(m => m.Attaches)
                .HasForeignKey(a => a.MemoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
