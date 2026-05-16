using System;
using System.Threading;
using System.Threading.Tasks;

namespace DZ_2_1.Model
{
    /// <summary>
    /// Класс EvenSumCalculator отвечает ТОЛЬКО за вычисления
    /// </summary>
    public class EvenSumCalculator
    {
        /// <summary>
        /// Асинхронно вычисляет сумму четных чисел от 1 до maxNumber
        /// </summary>
        public async Task<long> CalculateEvenSumAsync(
            int maxNumber,
            IProgress<int> progress,
            CancellationToken cancellationToken)
        {
            return await Task.Run(() =>
            {
                long sum = 0;
                int lastProgress = 0;

                Parallel.For(1, maxNumber + 1, (i, loopState) =>
                {
                    // Проверяем отмену
                    if (cancellationToken.IsCancellationRequested)
                    {
                        loopState.Stop();
                        return;
                    }

                    // Если число четное
                    if (i % 2 == 0)
                    {
                        Interlocked.Add(ref sum, i);
                    }

                    // Прогресс (каждые 1%)
                    int currentProgress = (i * 100) / maxNumber;
                    if (currentProgress > lastProgress)
                    {
                        lastProgress = currentProgress;
                        progress?.Report(currentProgress);
                    }
                });

                return sum;
            }, cancellationToken);
        }
    }
}