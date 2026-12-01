using movecard.Domain.Programs;

namespace movecard.Application.Ports
{
    /// <summary>运动程序的导入/导出。</summary>
    public interface IMotionProgramStore
    {
        MotionProgram Load(string path);

        void Save(MotionProgram program, string path);
    }
}
