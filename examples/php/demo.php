<?php
declare(strict_types=1);
/**
 * VrelonSlides — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './vrelonslides_ffi.so';
if (!is_file($libPath)) {
    echo "VrelonSlides PHP FFI Demo — Set RENDERLABELS_SDK_LIB to vrelonslides_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* vrelonslides_version(void);", $libPath);
echo "VrelonSlides Engine Version: " . FFI::string($ffi->vrelonslides_version()) . "\n";
