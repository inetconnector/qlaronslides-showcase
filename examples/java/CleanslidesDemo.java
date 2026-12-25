import java.nio.file.Files;
import java.nio.file.Path;

/**
 * VrelonSlides — Java Enterprise Integration Example (JNI / FFM Ready, Zero External JARs).
 */
public class CleanslidesDemo {
    public static void main(String[] args) {
        String lib = System.getenv().getOrDefault("RENDERLABELS_SDK_LIB", "vrelonslides_ffi");
        System.out.println("VrelonSlides Java Demo | Target native library: " + lib);
        System.out.println("Native C-ABI entrypoint: vrelonslides_version() | Exists locally: " + Files.exists(Path.of(lib)));
    }
}
