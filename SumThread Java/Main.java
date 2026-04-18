public class Main {
    public static void main(String[] args) throws InterruptedException {
        int numThreads = 8;  // CHANGE THIS: 2, 4, or 8
        int step = 1;
        int workTimeSeconds = 30;
        
        SumThread[] threads = new SumThread[numThreads];
        
        System.out.println("=== JAVA MULTITHREADING PROGRAM ===");
        System.out.println("Number of threads: " + numThreads);
        System.out.println("Sequence step: " + step);
        System.out.println("Work time: " + workTimeSeconds + " sec\n");
        
        for (int i = 0; i < numThreads; i++) {
            threads[i] = new SumThread(i, step);
            threads[i].start();
            System.out.println("Thread " + i + " started");
        }
        
        Thread.sleep(workTimeSeconds * 1000);
        
        System.out.println("\nStopping threads...");
        for (SumThread thread : threads) {
            thread.stopThread();
        }
        
        for (SumThread thread : threads) {
            thread.join();
        }
        
        System.out.println("\nALL THREADS FINISHED!");
    }
}