#include <iostream>
#include "vrelonslides.h"

int main() {
    CsBytes pptx = vrelonslides_create_demo_pptx();
    CsBytes pdf = vrelonslides_render_pdf(pptx.ptr, pptx.len, 2, 0);
    std::cout << "VrelonSlides C++ PDF/UA-1 Slides: " << pdf.len << " bytes\n";
    vrelonslides_free_bytes(pdf);
    vrelonslides_free_bytes(pptx);
    return 0;
}
