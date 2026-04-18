public class SumThread extends Thread {
    private final int id;
    private final int step;
    private volatile boolean running = true;
    private long sum = 0;
    private int count = 0;

    public SumThread(int id, int step) {
        this.id = id;
        this.step = step;
    }

    public void stopThread() {
        this.running = false;
    }

    @Override
    public void run() {
        int current = 0;
        while (running) {
            sum += current;
            count++;
            current += step;
            try { 
                Thread.sleep(0); 
            } catch (InterruptedException e) { 
                break; 
            }
        }
        System.out.println("Thread " + id + ": Sum = " + sum + ", Count = " + count);
    }
}