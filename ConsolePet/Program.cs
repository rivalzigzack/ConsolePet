using System.Text.Json;

namespace ConsolePet
{
    public class RobotPet
    {
        public string Name { get; set; } = "";
        public int Energy { get; set; }      // 0-100: заряд батареи
        public int Mood { get; set; }        // 0-100: настроение
        public int Trust { get; set; }       // 0-100: доверие к хозяину
        public int Health { get; set; }      // 0-100: здоровье систем
        public List<string> LastActions { get; set; } = new();

        private const int MaxRepeats = 3;

        public RobotPet(string name)
        {
            Name = name;
            Energy = 70;
            Mood = 60;
            Trust = 50;
            Health = 100;
            LastActions = new();
        }

        [System.Text.Json.Serialization.JsonConstructor]
        public RobotPet()
        {
            Name = "";
            Energy = 70;
            Mood = 60;
            Trust = 50;
            Health = 100;
            LastActions = new();
        }

        public string Charge()
        {
            if (IsActionRepeated(nameof(Charge)))
                return "⚡ *Робот ворчит:* Опять зарядка? Я же только что заряжался! Мне скучно.";

            if (Energy >= 100)
                return "🔋 *Робот:* У меня полный заряд! Не стоит меня перезаряжать.";

            Energy = Math.Min(100, Energy + 30);
            Mood = Math.Max(0, Mood - 5);
            Trust += 2;
            Health = Math.Max(0, Health - 2); // Износ батареи при зарядке
            AddAction(nameof(Charge));
            return "🔌 *Робот:* Бип-буп! Заряд пополняется... Спасибо, хозяин!";
        }

        public string Play()
        {
            if (IsActionRepeated(nameof(Play)))
                return "🎮 *Робот:* Эй! Я устал от этой игры. Давай что-то другое!";

            if (Energy < 20)
                return "🪫 *Робот:* У меня слишком мало энергии для игр... Мне нужна зарядка.";

            if (Mood < 30)
                return "😔 *Робот:* Мне грустно... Может, сначала поговорим?";

            if (Health < 40)
                return "🔧 *Робот:* Мне больно играть... Сначала почини меня!";

            Energy -= 15;
            Mood = Math.Min(100, Mood + 20);
            Trust = Math.Min(100, Trust + 5);
            Health = Math.Max(0, Health - 5);
            AddAction(nameof(Play));
            return "🎉 *Робот:* Ура! Играем! *издаёт радостные звуки*";
        }

        public string Talk()
        {
            if (IsActionRepeated(nameof(Talk)))
                return "💬 *Робот:* Мы уже три раза подряд говорим... Давай сделаем перерыв?";

            Mood = Math.Min(100, Mood + 10);
            Trust = Math.Min(100, Trust + 10);
            Energy = Math.Max(0, Energy - 5);
            Health = Math.Max(0, Health - 1); // Износ процессора от разговора
            AddAction(nameof(Talk));

            string[] phrases = new[]
            {
                "Знаешь, я мечтаю однажды увидеть настоящий лес.",
                "А что люди чувствуют, когда видят звёзды?",
                "Ты мой лучший друг! *мигает светодиодами*",
                "Интересно, а роботы тоже видят сны?",
                "Спасибо, что ты у меня есть! ❤️"
            };
            return $"💬 *Робот:* {phrases[Random.Shared.Next(phrases.Length)]}";
        }

        public string Rest()
        {
            if (IsActionRepeated(nameof(Rest)))
                return "😴 *Робот:* Я уже отдыхаю... Не буди меня!";

            Energy = Math.Min(100, Energy + 20);
            Health = Math.Min(100, Health + 10);
            Mood = Math.Max(0, Mood - 10);
            AddAction(nameof(Rest));
            return "💤 *Робот:* Включаю режим сна... *тихое гудение*";
        }

        public string Feed()
        {
            if (IsActionRepeated(nameof(Feed)))
                return "🔧 *Робот:* Я же не человек! Мне не нужна еда, только энергия!";

            Trust = Math.Max(0, Trust - 5);
            Mood = Math.Max(0, Mood - 10);
            Health = Math.Max(0, Health - 3); // Стресс от неправильной "еды"
            AddAction(nameof(Feed));
            return "🍕 *Робот:* Эээ... что это? Ой, только не пиццу в мои схемы!";
        }

        public string Clean()
        {
            if (IsActionRepeated(nameof(Clean)))
                return "🧹 *Робот:* Меня только что чистили! Не надо снова!";

            if (Energy < 10)
                return "🪫 *Робот:* У меня нет сил даже на чистку... Заряди меня сначала.";

            Energy -= 10;
            Health = Math.Min(100, Health + 25);
            Trust = Math.Min(100, Trust + 8);
            Mood = Math.Min(100, Mood + 5);
            AddAction(nameof(Clean));
            return "✨ *Робот:* Ах, как приятно! Мои сенсоры сияют! Спасибо за заботу!";
        }

        public string Update()
        {
            if (IsActionRepeated(nameof(Update)))
                return "💾 *Робот:* Обновление уже установлено! Не надо снова!";

            if (Energy < 30)
                return "🪫 *Робот:* Недостаточно энергии для обновления. Нужно хотя бы 30%.";

            Energy -= 25;
            Health = Math.Min(100, Health + 15);
            Mood = Math.Min(100, Mood + 15);
            Trust = Math.Min(100, Trust + 5);
            AddAction(nameof(Update));

            string[] updateMessages = new[]
            {
                "🆙 *Робот:* Обновление драйверов завершено! Теперь я вижу мир ярче!",
                "🆙 *Робот:* Установлен патч эмоций v2.0! Я чувствую себя лучше!",
                "🆙 *Робот:* Оптимизация процессов завершена! Я стал эффективнее!",
                "🆙 *Робот:* Новые алгоритмы дружбы загружены! Я ещё больше тебя люблю!"
            };
            return updateMessages[Random.Shared.Next(updateMessages.Length)];
        }

        private bool IsActionRepeated(string action)
        {
            int count = 0;
            for (int i = LastActions.Count - 1; i >= 0; i--)
            {
                if (LastActions[i] == action)
                    count++;
                else
                    break;
            }
            return count >= MaxRepeats;
        }

        private void AddAction(string action)
        {
            LastActions.Add(action);
            if (LastActions.Count > 10)
                LastActions.RemoveAt(0);
        }

        public override string ToString()
        {
            string energyIcon = GetBar(Energy);
            string moodIcon = GetBar(Mood);
            string trustIcon = GetBar(Trust);
            string healthIcon = GetBar(Health);

            return $"""
                
                ╔══════════════════════════════════════════╗
                ║         🤖 {Name,-24} ║
                ╠══════════════════════════════════════════╣
                ║  Заряд:   [{energyIcon}] {Energy,3}% ║
                ║  Настр.:  [{moodIcon}] {Mood,3}% ║
                ║  Доверие: [{trustIcon}] {Trust,3}% ║
                ║  Здоровье:[{healthIcon}] {Health,3}% ║
                ╚══════════════════════════════════════════╝
                """;
        }

        private string GetBar(int value)
        {
            int filled = value / 10;
            return new string('█', filled) + new string('░', 10 - filled);
        }

        public string GetStatus()
        {
            if (Health <= 0) return "🚑 Робот критически повреждён! Срочно нужна чистка!";
            if (Energy <= 0) return "⚠️  Робот полностью разряжен...";
            if (Health < 30) return "🔧 Роботу нужна чистка систем!";
            if (Energy < 20) return "⚠️  Робот почти разряжен...";
            if (Mood < 30) return "😢 Робот грустит...";
            if (Trust < 30) return "😟 Робот вам не доверяет...";
            if (Energy > 80 && Mood > 70 && Trust > 70 && Health > 80) 
                return "✨ Робот счастлив и здоров как никогда!";
            return "🙂 Робот в нормальном состоянии.";
        }
    }

    internal class Program
    {
        private static readonly string SaveFile = Path.Combine(AppContext.BaseDirectory, "pet.json");

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            RobotPet pet = LoadPet();

            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║   🤖 Добро пожаловать в мир роботов!      ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");

            if (string.IsNullOrEmpty(pet.Name))
            {
                Console.Write("\nКак зовут твоего робота? ");
                pet.Name = Console.ReadLine() ?? "Робик";
                Console.WriteLine($"\nПривет, {pet.Name}! *робот машет рукой*");
            }
            else
            {
                Console.WriteLine($"\n👋 С возвращением, {pet.Name}!");
                Console.WriteLine(pet.GetStatus());
            }

            bool running = true;
            while (running)
            {
                Console.WriteLine(pet);
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. 🔋 Зарядить");
                Console.WriteLine("2. 🎮 Играть");
                Console.WriteLine("3. 💬 Поговорить");
                Console.WriteLine("4. 💤 Отдохнуть");
                Console.WriteLine("5. 🍕 Покормить (шутка)");
                Console.WriteLine("6. 🧹 Почистить системы");
                Console.WriteLine("7. 💾 Обновить ПО");
                Console.WriteLine("8. 🚪 Выйти");
                Console.WriteLine("9. 🗑️ Сбросить прогресс");
                Console.Write("\n> ");

                string? input = Console.ReadLine();
                
                // Обработка сброса отдельно (не сохраняем питомца)
                if (input == "9")
                {
                    string resetResponse = Reset(pet, ref running);
                    Console.WriteLine(resetResponse);
                    continue;
                }

                string response = input switch
                {
                    "1" => pet.Charge(),
                    "2" => pet.Play(),
                    "3" => pet.Talk(),
                    "4" => pet.Rest(),
                    "5" => pet.Feed(),
                    "6" => pet.Clean(),
                    "7" => pet.Update(),
                    "8" => Exit(pet, ref running),
                    _ => "❌ Неверная команда. Выберите от 1 до 9."
                };

                Console.WriteLine($"\n{response}");
                SavePet(pet);

                if (pet.Health <= 0)
                {
                    Console.WriteLine("\n🚑 Робот критически повреждён! Срочно выберите 'Почистить системы'!");
                }
                else if (pet.Energy <= 0)
                {
                    Console.WriteLine("\n⚠️  Робот полностью разряжен и выключился...");
                    Console.WriteLine("Срочно нужна зарядка! (выберите пункт 1)");
                }
            }
        }

        static string Exit(RobotPet pet, ref bool running)
        {
            SavePet(pet);
            running = false;
            return $"\n💾 {pet.Name} сохранён. До встречи! *машет на прощание*";
        }

        static string Reset(RobotPet pet, ref bool running)
        {
            Console.Write("\n⚠️  Вы уверены? Прогресс будет безвозвратно удалён. (да/нет): ");
            string? confirm = Console.ReadLine();
            if (confirm?.ToLower() == "да" || confirm?.ToLower() == "д")
            {
                ResetProgress();
                running = false;
                return "\n🗑️  Прогресс сброшен. Запустите программу заново для нового питомца.";
            }
            return "\n❌ Сброс отменён.";
        }

        static RobotPet LoadPet()
        {
            if (File.Exists(SaveFile))
            {
                try
                {
                    string json = File.ReadAllText(SaveFile);
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        AllowTrailingCommas = true
                    };
                    var pet = JsonSerializer.Deserialize<RobotPet>(json, options);
                    if (pet != null)
                    {
                        // Исправление для старых сохранений без Health
                        if (pet.Health == 0 && pet.Energy > 0 && pet.Mood > 0)
                            pet.Health = 100;
                        // Защита от null LastActions
                        if (pet.LastActions == null)
                            pet.LastActions = new();
                        // Естественное восстановление за время отсутствия
                        pet.Health = Math.Min(100, pet.Health + 10);
                        pet.Energy = Math.Min(100, pet.Energy + 10);
                        pet.Mood = Math.Min(100, pet.Mood + 5);
                        // Сброс истории действий (новый сеанс)
                        pet.LastActions.Clear();
                        return pet;
                    }
                }
                catch
                {
                    // Файл повреждён — создаём нового питомца
                }
            }
            return new RobotPet();
        }

        static void SavePet(RobotPet pet)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(pet, options);
            File.WriteAllText(SaveFile, json, System.Text.Encoding.UTF8);
        }

        static void ResetProgress()
        {
            if (File.Exists(SaveFile))
                File.Delete(SaveFile);
            Console.WriteLine("\n🗑️  Прогресс сброшен. При следующем запуске будет новый питомец.");
        }
    }
}
